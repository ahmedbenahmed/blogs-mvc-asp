using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace blogs.Repositories
{
    public class RemoteImageRepository: IImageRepository
    {

        readonly private IConfiguration _configuration;
        public RemoteImageRepository(IConfiguration configuration)
        {
           _configuration = configuration;
        }
        public async Task<string> UploadImageAsync(IFormFile file)
        {
            Account account = new Account(
    _configuration["Cloudinary:Account:Name"],
    _configuration["Cloudinary:Account:ApiKey"],
    _configuration["Cloudinary:Account:ApiSecret"]);

            Cloudinary cloudinary = new Cloudinary(account);
            cloudinary.Api.Secure = true;
            await using var stream = file.OpenReadStream();

            var result = await cloudinary.UploadAsync(
                new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream)
                });

            return result.SecureUrl.ToString();
        }
    }
}
