using blogs.Data;
using blogs.Models.ViewModel;
using blogs.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace blogs.Controllers
{
    [Authorize(Roles = "Admin, SuperAdmin")]
    public class AdminTagsController : Controller
    {
        public AdminTagsController(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }
        private readonly ITagRepository _tagRepository;
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddTagRequest model)
        {
            if (ModelState.IsValid)
            {
               await _tagRepository.CreateTagAsync(new Models.Domain.Tag()
               {
                   Name = model.Name,
                   DisplayName = model.DisplayName
               });


            }
            return RedirectToAction("List");
        }

        public async Task<IActionResult> List(
            string? searchInput,
            string? sortOrder,
            string? sortField)
        {
            ViewBag.SearchQuery = searchInput;
            ViewBag.SortOrder = sortOrder;
            ViewBag.SortField = sortField;

            ViewBag.NameSortParam =
                sortField == "Name" && sortOrder == "asc" ? "desc" : "asc";

            ViewBag.DisplayNameSortParam =
                sortField == "DisplayName" && sortOrder == "asc" ? "desc" : "asc";

            var tags = await _tagRepository.GetAllTagsAsync(
                searchInput, sortOrder, sortField);

            return View(tags.ToList());
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var tag = await _tagRepository.GetTagByIdAsync(id);
            if (tag != null)
            {
                var model = new EditTagRequest()
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    DisplayName = tag.DisplayName
                };
                return View(model);
            }
            return RedirectToAction("List");
        }
        [HttpPost]
        public async Task<IActionResult> Edit(EditTagRequest model)
        {
            if (ModelState.IsValid)
            {
                var tag = await _tagRepository.GetTagByIdAsync(model.Id);
                if (tag != null)
                {
                    tag.Name = model.Name;
                    tag.DisplayName = model.DisplayName;
                    await _tagRepository.UpdateTagAsync(tag);
                }
            }
            return RedirectToAction("List");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(EditTagRequest model)
        {
            var tag = await _tagRepository.GetTagByIdAsync(model.Id);
            if (tag != null)
            {
                await _tagRepository.DeleteTagAsync(tag.Id);
            }
            return RedirectToAction("List");
        }

        [AllowAnonymous]
        public IActionResult CheckRoles()
        {
            return Content(
                $"Authenticated: {User.Identity?.IsAuthenticated}, " +
                $"Name: {User.Identity?.Name}, " +
                $"Admin: {User.IsInRole("Admin")}, " +
                $"SuperAdmin: {User.IsInRole("SuperAdmin")}"
            );
        }

    }
}
