using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ExamMazeProjectWebservice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagesController : ControllerBase
    {
        [HttpGet]
        [Route("{imageName}")]
        public IActionResult GetImage(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return BadRequest("Image name must be provided.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(imageName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest("Unsupported image format.");

            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "images", imageName);
            if (!System.IO.File.Exists(imagePath))
                return NotFound();

            var contentType = extension == ".png" ? "image/png" : "image/jpeg";
            var fileBytes = System.IO.File.ReadAllBytes(imagePath);
            return File(fileBytes, contentType);
        }
    }
}
