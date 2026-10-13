using Microsoft.EntityFrameworkCore;

namespace blogs.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            
        }

        public DbSet<Models.Domain.BlogPost> BlogPosts { get; set; }
        public DbSet<Models.Domain.Tag> Tags { get; set; }

        public DbSet<Models.Domain.BlogPostLike> BlogPostLikes { get; set; }
        public DbSet<Models.Domain.BlogPostComment> BlogPostComments { get; set; }
    }
}
