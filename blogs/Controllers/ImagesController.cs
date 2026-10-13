using blogs.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blogs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository _imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }
        [HttpPost]
        public async Task<IActionResult> UploadAsync(IFormFile file)
        {
            // Handle image upload logic here
            var imageUrl = await _imageRepository.UploadImageAsync(file);
            if(imageUrl == null)
            {
                return BadRequest(new { Message = "Image upload failed." });
            }
            return Ok(new { Url = imageUrl });
        }
    }
}
