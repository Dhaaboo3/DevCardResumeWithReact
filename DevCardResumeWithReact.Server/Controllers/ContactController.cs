using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContactController(ILogger<ContactController> logger) : ControllerBase
{
    /// <summary>
    /// Accepts a contact message. Validation is handled by data annotations: invalid input returns
    /// 400 Bad Request with a ProblemDetails body listing each field error.
    /// Messages are logged, not persisted; connect an email or storage service here.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ContactResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Submit([FromBody] ContactRequest request)
    {
        var reference = Guid.NewGuid();
        logger.LogInformation("Contact message {Reference} received from {Email}", reference, request.Email);

        return Accepted(new ContactResponse("Thanks, your message has been received.", reference));
    }
}
