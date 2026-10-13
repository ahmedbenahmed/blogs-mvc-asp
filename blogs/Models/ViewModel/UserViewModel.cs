namespace blogs.Models.ViewModel
{
    public class UserViewModel
    {
        public List<User> Users { get; set; }
        public Guid UserID { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }

        public string Password { get; set; }
    }
}
