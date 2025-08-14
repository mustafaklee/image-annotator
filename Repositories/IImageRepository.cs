using App.Repositories.Dtos;
using App.Repositories.Results;
using System.Linq.Expressions;

namespace App.Repositories
{
    public interface IImageRepository
    {
        //valuetask  task'a göre bellekte daha az yer kaplar.
        ValueTask SaveTags(List<EtiketSecimDto> secimler,int doctorId);
        ValueTask<Object> LabeledFolders(int doctorId);
        ValueTask<Object> LabeledImages(int folderId,int doctorId);
        ValueTask<Object> Images(int doctorId,int page = 1, int pageSize = 40);
        ValueTask<Object> Tags();
        ValueTask MissingFolder(int folderId, string folderPath);
    }
}
