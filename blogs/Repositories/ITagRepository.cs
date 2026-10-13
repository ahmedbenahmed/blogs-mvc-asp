using System.Collections.Generic;
using System.Threading.Tasks;
using blogs.Models.Domain;
using blogs.Models.ViewModel;


namespace blogs.Repositories
{
    public interface ITagRepository
    {
        Task<IEnumerable<Tag>> GetAllTagsAsync(string? searchQuery, string? sortOrder= null, string? sortField= null);
        Task<Tag?> GetTagByIdAsync(Guid id);
        Task<Tag> CreateTagAsync(Tag tag);
        Task<Tag> UpdateTagAsync(Tag tag);
        Task<bool> DeleteTagAsync(Guid id);

    }
}
