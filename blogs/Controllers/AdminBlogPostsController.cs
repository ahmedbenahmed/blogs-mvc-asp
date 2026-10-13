using blogs.Models.ViewModel;
using blogs.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using blogs.Models.Domain;
using Microsoft.AspNetCore.Authorization;

namespace blogs.Controllers
{
    [Authorize(Roles = "Admin, SuperAdmin")]
    public class AdminBlogPostsController : Controller
    {
        private readonly ITagRepository _tagRepository;
        private readonly IBlogPostRepository _blogPostRepository;

        public AdminBlogPostsController(ITagRepository tagRepository, IBlogPostRepository blogPostRepository)
        {
            _tagRepository = tagRepository;
            _blogPostRepository = blogPostRepository;
        }
        [Authorize(Roles = "Admin, SuperAdmin")]
        public async Task<IActionResult> Add()
        {
            var tags = await _tagRepository.GetAllTagsAsync(null);
            var model = new AddBlogPostRequest()
            {
                Tags = tags.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
            };

            return View(model);
        }



        [HttpPost]
        public async Task<IActionResult> Add(AddBlogPostRequest model)
        {
            var blogPost = new BlogPost
            {
                Heading = model.Heading,
                PageTitle = model.PageTitle,
                Content = model.Content,
                ShortDescription = model.ShortDescription,
                FeaturedImageUrl = model.FeaturedImageUrl,
                UrlHandle = model.UrlHandle,
                PublishedDate = model.PublishedDate,
                Author = model.Author,
                Visible = model.Visible,
               
            };
            
            var selectedTags = new List<Tag>();
            foreach (var tagId in model.SelectedTags)
            {
                var tag = await _tagRepository.GetTagByIdAsync(Guid.Parse(tagId));
                if (tag != null)
                {
                    selectedTags.Add(tag);
                }
            }
            blogPost.Tags = selectedTags;
            await _blogPostRepository.CreateBlogPostAsync(blogPost);

            return RedirectToAction("Add");
        }

        public async Task<IActionResult> List()
        {

            var blogPosts = await _blogPostRepository.GetAllBlogPostsAsync();
            return View(blogPosts);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var allTags = await _tagRepository.GetAllTagsAsync(null);
            var blogPost = await _blogPostRepository.GetBlogPostByIdAsync(id);
            if (blogPost != null)
            {
                var model = new EditBlogPostRequest()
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
                    Tags = allTags.Select(tag => new SelectListItem
                    {
                        Text = tag.Name,
                        Value = tag.Id.ToString()
                    }),

                    SelectedTags = blogPost.Tags
                .Select(tag => tag.Id.ToString())
                .ToList()
                };
                return View(model);
            }
            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditBlogPostRequest model)
        {
            var blogPost = await _blogPostRepository.GetBlogPostByIdAsync(model.Id);
            if (blogPost != null)
            {
                blogPost.Heading = model.Heading;
                blogPost.PageTitle = model.PageTitle;
                blogPost.Content = model.Content;
                blogPost.ShortDescription = model.ShortDescription;
                blogPost.FeaturedImageUrl = model.FeaturedImageUrl;
                blogPost.UrlHandle = model.UrlHandle;
                blogPost.PublishedDate = model.PublishedDate;
                blogPost.Author = model.Author;
                blogPost.Visible = model.Visible;

                var selectedTags = new List<Tag>();
                foreach (var tagId in model.SelectedTags)
                {
                    var tag = await _tagRepository.GetTagByIdAsync(Guid.Parse(tagId));
                    if (tag != null)
                    {
                        selectedTags.Add(tag);
                    }
                }
                blogPost.Tags = selectedTags;

                await _blogPostRepository.UpdateBlogPostAsync(blogPost);
            }

            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(EditBlogPostRequest model)
        {
            var blogPost = await _blogPostRepository.GetBlogPostByIdAsync(model.Id);
            if (blogPost != null)
            {
                await _blogPostRepository.DeleteBlogPostAsync(blogPost.Id);
            }
            return RedirectToAction("List");
        }

       
    }
}
