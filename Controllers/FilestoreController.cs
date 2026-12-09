using FileStoreAPI.Servicies.InterFaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileStore _fileStore;

        public FilesController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _fileStore.UploadAssync(formFile);

            if (up is null)
            {
                return StatusCode(404, up);
            }

            return StatusCode(201, up);
        }
    }
}