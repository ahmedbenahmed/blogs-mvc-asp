using blogs.Models.Domain;
using blogs.Models.ViewModel;
using blogs.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blogs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostLikeController : ControllerBase
    {
        private readonly IBlogPostLikeRepository _blogPostLikeRepository;

        public BlogPostLikeController(IBlogPostLikeRepository blogPostLikeRepository)
        {
            _blogPostLikeRepository = blogPostLikeRepository;
        }

        [HttpPost]
        [Route("like")]
        public async Task<IActionResult> LikeBlogPost([FromBody] BlogPostLikeRequest request)
        {
            var blogPostLike = new BlogPostLike
            {
                BlogPostID = request.BlogPostID,
                UserID = request.UserID
            };

            await _blogPostLikeRepository.CreateBlogPostLikeAsync(blogPostLike);
            return Ok(new { message = "Liked successfully" });
        }

        [HttpGet]
        [Route("{blogPostId:Guid}")]
        public async Task<IActionResult> GetLikeCount(Guid blogPostId)
        {
            var likeCount = await _blogPostLikeRepository.GetTotalBlogPostLikesAsync(blogPostId);
            return Ok(new { likes = likeCount });
        }
    }
}
