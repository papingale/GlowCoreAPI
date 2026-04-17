using GlowCoreAPI.Models;
using GlowCoreAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GlowCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantsController : ControllerBase
    {
        private readonly JwtValidationService _jwtService;
        private readonly TenantDatabaseService _dbService;
        private readonly KeyVaultService _keyVault;
        public TenantsController(JwtValidationService jwtService, TenantDatabaseService dbService, KeyVaultService keyVault)
        {
            _jwtService = jwtService;
            _dbService = dbService;
            _keyVault = keyVault;
        }

        [HttpPost("process")]
        public async Task<IActionResult> Process([FromBody] TenantRequest request)
        {
            // Extract headers
            string? authHeader = Request.Headers["Authorization"];
            string? tenantId = Request.Headers["X-Tenant-ID"];
            string? subscriptionKey = Request.Headers["Ocp-Apim-Subscription-Key"];

            if (string.IsNullOrWhiteSpace(authHeader))
                return Unauthorized("Missing Authorization header");

            if (!authHeader.StartsWith("Bearer "))
                return Unauthorized("Invalid Authorization header");

            var token = authHeader.Substring("Bearer ".Length);

            // Validate JWT
            var principal = _jwtService.ValidateToken(token);
            if (principal == null)
                return Unauthorized("Invalid or expired JWT token");

            // Validate tenant ID
            if (string.IsNullOrWhiteSpace(tenantId))
                return BadRequest("Missing X-Tenant-ID header");

            // Validate subscription key (basic check)
            if (string.IsNullOrWhiteSpace(subscriptionKey))
                return Unauthorized("Missing subscription key");

            // --- Fetch tenant DB connection from Key Vault ---
            string secretName = $"{tenantId}-db-connection";
            string? connectionString = await _keyVault.GetSecretAsync(secretName);

            if (string.IsNullOrEmpty(connectionString))
                return StatusCode(500, "Tenant database configuration not found");


            return Ok(new
            {
                Message = "Success",
                Tenant = tenantId,
                DatabaseSecretRetrieved = true,
                User = principal.Identity?.Name
            });


            //// Multi-tenant DB logic
            //var dbResult = await _dbService.ExecuteTenantQueryAsync(tenantId);

            //return Ok(new
            //{
            //    Message = "Successful",
            //    Tenant = tenantId,
            //    DatabaseResult = dbResult,
            //    User = principal.Identity?.Name,
            //    ReceivedMessage = request.Message
            //});
        }
    }

}
