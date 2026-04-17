using Azure.Core;
using Azure.Identity;
using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GlowCoreAPI.Services.GlowContextServices.DBContextFactory
{
    public static class DbContextFactory
    {
        private static readonly DefaultAzureCredential _credential = new DefaultAzureCredential();

        public static async Task<GlowCoreAPIContext> CreateContextAsync(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("GlowCoreAPIContext");
            var sqlConnection = new SqlConnection(connectionString);

            try
            {
                // Acquire Azure SQL access token
                var tokenRequest = new TokenRequestContext(new[] { "https://database.windows.net/.default" });
                var token = await _credential.GetTokenAsync(tokenRequest);

                sqlConnection.AccessToken = token.Token;

                // Create EF Core DbContextOptions using this live Azure SQL connection
                var optionsBuilder = new DbContextOptionsBuilder<GlowCoreAPIContext>()
                    .UseSqlServer(sqlConnection);

                return new GlowCoreAPIContext(optionsBuilder.Options);
            }
            catch (Exception ex)
            {
                sqlConnection.Dispose();
                throw new Exception("Failed to authenticate with Azure SQL using Managed Identity.", ex);
            }
        }
    }
}