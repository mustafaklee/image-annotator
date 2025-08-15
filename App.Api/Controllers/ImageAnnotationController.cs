using App.Repositories.Dtos.Images;
using App.Services.Products;
using Microsoft.AspNetCore.Mvc;

namespace App.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ImageAnnotationController(IImageService ımageService) : CustomBaseController
    {
        [HttpPost]
        public async Task<IActionResult> SaveTags(List<EtiketSecimDto> secimler)
        {
            return CreateActionResult(await ımageService.SaveTags(secimler));
        }

        [HttpGet("{page:int}/{pageSize:int}")]
        public async Task<IActionResult> Image(int page = 1, int pageSize = 40)
        {
            return CreateActionResult(await ımageService.Images(page, pageSize));
        }

        [HttpGet("{page:int}/{pageSize:int}")]
        public async Task<IActionResult> LabeledFolders(int page = 1, int pageSize = 40)
        {
            return CreateActionResult(await ımageService.LabeledFolders(page,pageSize));
        }
        [HttpGet("{folderId:int}")]
        public async Task<IActionResult> LabeledImages(int folderId)
        {
            return CreateActionResult(await ımageService.LabeledImages(folderId));
        }

        [HttpPost("{folderId:int}/{folderPath}")]
        public async Task<IActionResult> MissingFolder(int folderId, string folderPath)
        {
            return CreateActionResult(await ımageService.MissingFolder(folderId, folderPath));
        }

        [HttpGet("{page:int}/{pageSize:int}")]
        public async Task<IActionResult> FailFolders(int page = 1, int pageSize = 40)
        {
            return CreateActionResult(await ımageService.FailFolders(page, pageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Tags()
        {
            return CreateActionResult(await ımageService.Tags());
        }
    }
}
