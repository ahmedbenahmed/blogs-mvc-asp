using blogs.Data;
using blogs.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace blogs.Repositories
{
    public class BlogPostLikeRepository : IBlogPostLikeRepository
    {
        private readonly ApplicationDbContext _context;

        public BlogPostLikeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BlogPostLike> CreateBlogPostLikeAsync(BlogPostLike blogPostLike)
        {
            await _context.BlogPostLikes.AddAsync(blogPostLike);
            await _context.SaveChangesAsync();
            return blogPostLike;
        }

        public async Task<int> GetTotalBlogPostLikesAsync(Guid blogPostId)
        {
            return await _context.BlogPostLikes.CountAsync(bpl => bpl.BlogPostID == blogPostId);
        }
    }
}
