using DevCardResumeWithReact.Server.Models;

namespace DevCardResumeWithReact.Server.Services;

public interface IPortfolioDataService
{
    ProfileDto GetProfile();
    IReadOnlyList<ProjectSummary> GetProjects();
    ProjectDetail? GetProjectDetail(string slug);
    IReadOnlyList<BlogSummary> GetBlogPosts();
    BlogPost? GetBlogPost(string slug);
    ServicesDto GetServices();
    ResumeDto GetResume();
    IReadOnlyList<Testimonial> GetTestimonials();
}
