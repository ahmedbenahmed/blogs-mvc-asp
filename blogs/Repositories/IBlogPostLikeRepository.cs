using blogs.Models.Domain;

namespace blogs.Repositories
{
    public interface IBlogPostLikeRepository
    {
        Task<BlogPostLike> CreateBlogPostLikeAsync(BlogPostLike blogPostLike);


        Task<int> GetTotalBlogPostLikesAsync(Guid blogPostId);

    }
}
