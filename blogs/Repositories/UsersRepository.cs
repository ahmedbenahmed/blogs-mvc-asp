using blogs.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace blogs.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly AuthDbContext _context;
        public UsersRepository(AuthDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<IdentityUser>> ListUsersAsync()
        {
            var users = await _context.Users.ToListAsync();

            var superAdminUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == "superadmin");

            var returnedUsers = users.Where(u => u != superAdminUser);
            return returnedUsers;
        }

        public async Task CreateUser(string userName, string email, string password, bool isAdmin)
        {
            var user = new IdentityUser
            {
                UserName = userName,
                Email = email
            };
            var passwordHasher = new PasswordHasher<IdentityUser>();
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            _context.Users.Add(user);

            await _context.SaveChangesAsync();
            await AssignRoleToUser(user, isAdmin);
        }

        private async Task AssignRoleToUser(IdentityUser user, bool isAdmin)
        {
            _context.UserRoles.Add(new IdentityUserRole<string>
            {
                UserId = user.Id,
                RoleId = isAdmin ? "02174cf0–9412–4cfe-afbf-59f706d72cf7" : "02174cf0–9412–4cfe-afbf-59f706d72cf8"
            });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId.ToString());
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
