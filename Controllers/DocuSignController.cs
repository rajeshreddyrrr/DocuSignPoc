using DocuSignPoc.Models;
using DocuSignPoc.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/docusign")]
public class DocuSignController : ControllerBase
{
    private readonly DocuSignService _service;

    public DocuSignController(DocuSignService service)
    {
        _service = service;
    }

    [HttpGet("templates")]
    public IActionResult GetTemplates()
    {
        var data = _service.GetTemplates();
        return Ok(data);
    }

    [HttpGet("envelopes")]
    public IActionResult GetEnvelopes()
    {
        var data = _service.GetEnvelopes();
        return Ok(data);
    }
    // 🔹 Send Document
    [HttpPost("send")]
    public IActionResult Send([FromBody] SendRequest request)
    {
        var envelopeId = _service.SendEnvelope(
            request.Email,
            request.Name,
            request.TemplateId
        );

        return Ok(new { EnvelopeId = envelopeId });
    }

    // 🔹 Get Status
    [HttpGet("status/{envelopeId}")]
    public IActionResult Status(string envelopeId)
    {
        var status = _service.GetStatus(envelopeId);
        return Ok(new { Status = status });
    }

    // 🔹 Download Signed Document
    [HttpGet("download/{envelopeId}")]
    public IActionResult Download(string envelopeId)
    {
        var fileBytes = _service.DownloadDocument(envelopeId);

        return File(fileBytes, "application/pdf", "SignedDocument.pdf");
    }

    // 🔹 Webhook (Optional)
    //[HttpPost("webhook")]
    //public IActionResult Webhook([FromBody] object data)
    //{
    //    // Parse envelopeId & status if needed
    //    return Ok();
    //}
}