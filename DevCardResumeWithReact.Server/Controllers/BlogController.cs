using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BlogController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Blog post listing (without bodies).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BlogSummary>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<BlogSummary>> GetAll() => Ok(data.GetBlogPosts());

    /// <summary>A single blog post, including its body and optional code sample.</summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(BlogPost), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<BlogPost> GetBySlug(string slug)
    {
        var post = data.GetBlogPost(slug);
        return post is null ? NotFound() : Ok(post);
    }
}
