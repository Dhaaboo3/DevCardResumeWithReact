using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TestimonialsController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Client testimonials for the carousel.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Testimonial>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Testimonial>> GetAll() => Ok(data.GetTestimonials());
}
