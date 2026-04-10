using DocuSign.eSign.Client;
using DocuSignPoc.Models;
using Microsoft.Extensions.Options;

namespace DocuSignPoc.Services
{
    public class DocuSignAuthService
    {
        private readonly DocuSignSettings _settings;

        public DocuSignAuthService(IOptions<DocuSignSettings> settings)
        {
            _settings = settings.Value;
        }

        public string GetAccessToken()
        {
            var apiClient = new DocuSignClient();
            var privateKeyBytes = System.IO.File.ReadAllBytes(_settings.PrivateKeyPath);

            var tokenResponse = apiClient.RequestJWTUserToken(
                _settings.ClientId,
                _settings.UserId,
                _settings.AuthServer,
                privateKeyBytes,
                1);

            return tokenResponse.access_token;
        }
    }
}
