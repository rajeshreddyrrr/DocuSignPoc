using DocuSign.eSign.Api;
using DocuSign.eSign.Client;
using DocuSign.eSign.Model;
using DocuSignPoc.Services;

public class DocuSignService
{
    private readonly IConfiguration _config;
    private readonly DocuSignAuthService _auth;

    public DocuSignService(IConfiguration config, DocuSignAuthService auth)
    {
        _config = config;
        _auth = auth;
    }

    private EnvelopesApi GetApiClient()
    {
        var accessToken = _auth.GetAccessToken();

        var apiClient = new ApiClient(_config["DocuSign:BasePath"]);
        apiClient.Configuration.DefaultHeader.Add("Authorization", "Bearer " + accessToken);

        return new EnvelopesApi(apiClient);
    }

    public List<object> GetTemplates()
    {
        var accessToken = _auth.GetAccessToken();

        var apiClient = new ApiClient(_config["DocuSign:BasePath"]);
        apiClient.Configuration.DefaultHeader.Add("Authorization", "Bearer " + accessToken);

        var templatesApi = new TemplatesApi(apiClient);

        var result = templatesApi.ListTemplates(
            _config["DocuSign:AccountId"]
        );

        return result.EnvelopeTemplates.Select(t => new
        {
            TemplateId = t.TemplateId,
            Name = t.Name,
            Description = t.Description,
            CreatedDate = t.Created
        }).Cast<object>().ToList();
    }


    // 🔹 Send Envelope using Template
    public string SendEnvelope(string email, string name, string templateId)
    {
        if (string.IsNullOrWhiteSpace(templateId))
            throw new Exception("TemplateId is NULL or EMPTY");

        var envelopesApi = GetApiClient();

        var envelope = new EnvelopeDefinition
        {
            TemplateId = templateId,
            Status = "sent",
            TemplateRoles = new List<TemplateRole>
        {
            new TemplateRole
            {
                Email = email,
                Name = name,
                RoleName = "Signer"
            }
        }
        };

        var result = envelopesApi.CreateEnvelope(
            _config["DocuSign:AccountId"],
            envelope
        );

        return result.EnvelopeId;
    }

    // 🔹 Get Envelope Status
    public string GetStatus(string envelopeId)
    {
        var envelopesApi = GetApiClient();

        var envelope = envelopesApi.GetEnvelope(
            _config["DocuSign:AccountId"],
            envelopeId
        );

        return envelope.Status;
    }

    // 🔹 Download Signed Document
    public byte[] DownloadDocument(string envelopeId)
    {
        var envelopesApi = GetApiClient();

        using (var stream = envelopesApi.GetDocument(
            _config["DocuSign:AccountId"],
            envelopeId,
            "combined"
        ))
        using (var memoryStream = new MemoryStream())
        {
            stream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }


    }

    public List<object> GetEnvelopes()
    {
        var accessToken = _auth.GetAccessToken();

        var apiClient = new ApiClient(_config["DocuSign:BasePath"]);
        apiClient.Configuration.DefaultHeader.Add("Authorization", "Bearer " + accessToken);

        var envelopesApi = new EnvelopesApi(apiClient);

        var options = new EnvelopesApi.ListStatusChangesOptions
        {
            fromDate = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd")
        };

        var result = envelopesApi.ListStatusChanges(
            _config["DocuSign:AccountId"],
            options
        );

        return result.Envelopes.Select(e => new
        {
            EnvelopeId = e.EnvelopeId,
            Subject = e.EmailSubject,
            Status = e.Status,
            CreatedDate = e.CreatedDateTime
        }).Cast<object>().ToList();
    }
}