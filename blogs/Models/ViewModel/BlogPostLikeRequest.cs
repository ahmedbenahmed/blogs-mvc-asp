namespace blogs.Models.ViewModel
{
    public class BlogPostLikeRequest
    {
        public Guid BlogPostID { get; set; }
        public Guid UserID { get; set; }
    }
}
