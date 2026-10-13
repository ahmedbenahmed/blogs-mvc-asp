using Microsoft.AspNetCore.Identity;

namespace blogs.Repositories
{
    public interface IUsersRepository
    {
        Task<IEnumerable<IdentityUser>> ListUsersAsync();
        Task CreateUser(string userName, string email, string password, bool isAdmin);
        Task DeleteUserAsync(Guid userId);
    }
}
