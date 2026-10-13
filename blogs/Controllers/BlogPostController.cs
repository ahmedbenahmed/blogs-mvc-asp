using blogs.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace blogs.Controllers
{
    public class BlogPostController : Controller
    {
        private readonly IBlogPostRepository _blogPostRepository;
        private readonly IBlogPostLikeRepository _blogPostLikeRepository;

        public BlogPostController(IBlogPostRepository blogPostRepository, IBlogPostLikeRepository blogPostLikeRepository)
        {
            _blogPostRepository = blogPostRepository;
            _blogPostLikeRepository = blogPostLikeRepository;
        }
        public async Task<IActionResult> Index(string urlHandle)
        {
            var blogPost = await _blogPostRepository.GetBlogPostByUrlHandleAsync(urlHandle);

            var BlogPostLikeCount = await _blogPostLikeRepository.GetTotalBlogPostLikesAsync(blogPost.Id);

            var blogPostDetailsViewModel = new Models.ViewModel.BlogPostDetailsViewModel
            {
                Id = blogPost.Id,
                Heading = blogPost.Heading,
                PageTitle = blogPost.PageTitle,
                Content = blogPost.Content,
                ShortDescription = blogPost.ShortDescription,
                FeaturedImageUrl = blogPost.FeaturedImageUrl,
                UrlHandle = blogPost.UrlHandle,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                Visible = blogPost.Visible,
                Tags = blogPost.Tags,
                LikesCount = BlogPostLikeCount
            };

            return View(blogPostDetailsViewModel);
        }
    }
}
