using Vitour.Dtos.BlogPostDtos;

namespace Vitour.Services.BlogPostServices
{
    public interface IBlogPostService
    {
        Task<List<ResultBlogPostDto>> GetAllBlogPostAsync();
        Task<List<ResultBlogPostDto>> GetFilteredBlogPostsAsync(string categoryId, string tag);
        Task CreateBlogPostAsync(CreateBlogPostDto createBlogPostDto);
        Task UpdateBlogPostAsync(UpdateBlogPostDto updateBlogPostDto);
        Task DeleteBlogPostAsync(string id);
        Task<ResultBlogPostDto> GetBlogPostByIdAsync(string id);
        Task<ResultBlogPostDto> GetBlogPostByUrlAsync(string blogUrl);
    }
}
