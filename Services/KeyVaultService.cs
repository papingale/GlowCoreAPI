
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace GlowCoreAPI.Services
{  
    public class KeyVaultService
    {
        private readonly SecretClient _secretClient;

        public KeyVaultService(IConfiguration config)
        {
            var keyVaultUrl = config["KeyVault:Url"];

            _secretClient = new SecretClient(
                new Uri(keyVaultUrl),
                new DefaultAzureCredential()
            );
        }

        public async Task<string?> GetSecretAsync(string secretName)
        {
            try
            {
                KeyVaultSecret secret = await _secretClient.GetSecretAsync(secretName);
                return secret.Value;
            }
            catch
            {
                return null;
            }
        }
    }
}
