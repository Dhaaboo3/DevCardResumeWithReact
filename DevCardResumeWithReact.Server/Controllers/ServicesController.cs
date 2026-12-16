using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ServicesController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Service packages and the feature comparison matrix.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ServicesDto), StatusCodes.Status200OK)]
    public ActionResult<ServicesDto> Get() => Ok(data.GetServices());
}
