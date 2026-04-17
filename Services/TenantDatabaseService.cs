using Microsoft.Data.SqlClient;

namespace GlowCoreAPI.Services
{
    public class TenantDatabaseService
    {
        private readonly IConfiguration _config;

        public TenantDatabaseService(IConfiguration config)
        {
            _config = config;
        }

        public string? GetConnectionString(string tenantId)
        {
            return _config.GetSection("TenantDatabases")[tenantId];
        }

        public async Task<string> ExecuteTenantQueryAsync(string tenantId)
        {
            var connString = GetConnectionString(tenantId);

            if (string.IsNullOrEmpty(connString))
                return $"No database configured for tenant {tenantId}";

            using var conn = new SqlConnection(connString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("SELECT TOP 1 Name FROM Users", conn);
            var result = await cmd.ExecuteScalarAsync();

            return result?.ToString() ?? "No data";
        }
    }

}
