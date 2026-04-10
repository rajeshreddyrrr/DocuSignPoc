namespace DocuSignPoc.Models
{
    public class DocuSignSettings
    {
        public string ClientId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string AccountId { get; set; } = string.Empty;
        public string AuthServer { get; set; } = string.Empty;
        public string BasePath { get; set; } = string.Empty;
        public string PrivateKeyPath { get; set; } = string.Empty;
        public string TemplateId { get; set; } = string.Empty;
        public string WebhookSecret { get; set; } = string.Empty;
    }
}
