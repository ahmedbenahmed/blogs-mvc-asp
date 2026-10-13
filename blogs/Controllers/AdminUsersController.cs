using blogs.Models.ViewModel;
using blogs.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace blogs.Controllers
{
    public class AdminUsersController : Controller
    {
        private readonly IUsersRepository _usersRepository;

        public AdminUsersController(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }

        public async Task<IActionResult> List()
        {
            var users = await _usersRepository.ListUsersAsync();
            var usersList = users.Select(u => new User
            {
                UserID = Guid.Parse(u.Id),
                UserName = u.UserName,
                Email = u.Email
            }).ToList();
            var userViewModel = new UserViewModel
            {
                Users = usersList
            };
            return View(userViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> List(UserViewModel userViewModel)
        {
            await _usersRepository.CreateUser(userViewModel.UserName, userViewModel.Email, userViewModel.Password, userViewModel.IsAdmin);
            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid userId)
        {
            await _usersRepository.DeleteUserAsync(userId);
            return RedirectToAction("List");
        }
    }
}
