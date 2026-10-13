using blogs.Models.Domain;
using blogs.Models.ViewModel;

namespace blogs.Repositories
{
    public interface IBlogPostRepository
    {
        Task<BlogPost> CreateBlogPostAsync(BlogPost blogPost);
        Task<IEnumerable<BlogPost>> GetAllBlogPostsAsync();
        Task<BlogPost?> GetBlogPostByIdAsync(Guid id);
        Task<BlogPost> UpdateBlogPostAsync(BlogPost blogPost);
        Task<bool> DeleteBlogPostAsync(Guid id);
        Task<BlogPost?> GetBlogPostByUrlHandleAsync(string urlHandle);
    }
}
