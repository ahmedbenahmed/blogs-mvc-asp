namespace blogs.Repositories
{
    public interface IImageRepository
    {
        public Task<string> UploadImageAsync(IFormFile file);
    }
}
