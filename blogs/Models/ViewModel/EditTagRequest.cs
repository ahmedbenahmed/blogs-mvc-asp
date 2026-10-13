using System.ComponentModel.DataAnnotations;

namespace blogs.Models.ViewModel
{
    public class EditTagRequest
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Display Name is required")]
        public string DisplayName { get; set; }
    }
}
