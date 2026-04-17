using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GlowCoreAPI.Services
{
    public class JwtValidationService
    {
        private readonly IConfiguration _config;

        public JwtValidationService(IConfiguration config)
        {
            _config = config;
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();

            var authority = _config["Jwt:Authority"];
            var audience = _config["Jwt:Audience"];

            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = authority,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = GetSigningKeys(authority),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(2)
            };

            try
            {
                return handler.ValidateToken(token, parameters, out _);
            }
            catch
            {
                return null;
            }
        }

        private IEnumerable<SecurityKey> GetSigningKeys(string authority)
        {
            var configManager = new Microsoft.IdentityModel.Protocols.ConfigurationManager<OpenIdConnectConfiguration>(
            $"{authority}/.well-known/openid-configuration",
            new Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectConfigurationRetriever());

            var openIdConfig = configManager.GetConfigurationAsync().Result;
            return openIdConfig.SigningKeys;
        }
    }

}
