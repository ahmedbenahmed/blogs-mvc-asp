using blogs.Data;
using blogs.Models.Domain;
using blogs.Models.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace blogs.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly ApplicationDbContext _context;

        public TagRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Tag> CreateTagAsync(Tag tag)
        {
           
            await _context.Tags.AddAsync(tag);
            await _context.SaveChangesAsync();

            return tag;
        }       

        public async Task<bool> DeleteTagAsync(Guid id)
        {
            var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id);
            if (tag != null)
            {
                _context.Tags.Remove(tag);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Tag>> GetAllTagsAsync(string? searchQuery, string? sortOrder = null, string? sortField = null)
        {
            
            var query = _context.Tags.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(t =>
                    t.Name.Contains(searchQuery) ||
                    t.DisplayName.Contains(searchQuery));
            }
            if(!string.IsNullOrWhiteSpace(sortField))
            {
                if (sortField.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortOrder?.Equals("desc", StringComparison.OrdinalIgnoreCase) == true
                        ? query.OrderByDescending(t => t.Name)
                        : query.OrderBy(t => t.Name);
                }
                else if (sortField.Equals("DisplayName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortOrder?.Equals("desc", StringComparison.OrdinalIgnoreCase) == true
                        ? query.OrderByDescending(t => t.DisplayName)
                        : query.OrderBy(t => t.DisplayName);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<Tag?> GetTagByIdAsync(Guid id)
        {
            return await _context.Tags.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Tag> UpdateTagAsync(Tag tag)
        {
            _context.Tags.Update(tag);
            await _context.SaveChangesAsync();
            return tag;
        }
    }
}
