using App.Repositories.Dtos.Images;
using App.Repositories.Results;

namespace App.Services.Products
{
    public interface IImageService
    {
        Task<IDataResult<Object>> SaveTags(List<EtiketSecimDto> secimler);
        Task<IDataResult<Object>> LabeledFolders(int page,int pageSize);
        Task<IDataResult<Object>> LabeledImages(int folderId);
        Task<IDataResult<Object>> Images(int page = 1, int pageSize = 40);
        Task<IDataResult<Object>> Tags();
        Task<IDataResult<Object>> MissingFolder(int folderId, string folderPath);
        Task<IDataResult<Object>> FailFolders(int page, int pageSize);
    }
}
