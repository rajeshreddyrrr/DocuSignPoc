namespace DocuSignPoc.Models
{
    public class SendDocumentRequest
    {
        public string SignerEmail { get; set; } = string.Empty;
        public string SignerName { get; set; } = string.Empty;
        public string EmailSubject { get; set; } = "Please sign this document";
        public IFormFile Document { get; set; } = null!;
    }
}
