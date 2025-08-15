using App.Repositories;
using App.Repositories.Dtos.Images;
using App.Repositories.Results;
using IResult = App.Repositories.Results.IResult;
namespace App.Services.Products
{
    public class ImageService(IImageRepository ımageRepository,IUnitOfWork unitOfWork):IImageService
    {
        //httpContextAccessor.HttpContext?.User?.FindFirst("doktorId")?.Value
        public int doctorId =3;

        public async Task<IDataResult<object>> FailFolders(int page, int pageSize)
        {
            var result = await ımageRepository.FailFolders(page, pageSize);
            if (result is null)
            {
                return new ErrorDataResult<Object>("Hatalı Klasör bulunamadı.");
            }
            return new SuccessDataResult<Object>(result, "Hatalı Klasörler başarıyla getirildi.");
        }

        public async Task<IDataResult<Object>> Images(int page = 1, int pageSize = 40)
        {
            var result = await ımageRepository.Images(doctorId, page, pageSize);
            if (result is null)
            {
                return new ErrorDataResult<Object>("Fotoğraf bulunamadı.");
            }
            return new SuccessDataResult<Object>(result, "Fotoğraflar başarıyla getirildi.");
        }

        public async Task<IDataResult<Object>> LabeledFolders(int page,int pageSize)
        {
            if(doctorId <= 0)
            {
                return new ErrorDataResult<Object>("Eksik parametreler.");
            }
            var result = await ımageRepository.LabeledFolders(doctorId,page,pageSize);
            if (result is null)
            {
                return new ErrorDataResult<Object>("Etiketlenmiş klasör bulunamadı.");
            }
            return new SuccessDataResult<Object>(result, "Etiketli klasörler başarıyla getirildi.");
        }

        public async Task<IDataResult<Object>> LabeledImages(int folderId)
        {
            if(folderId <= 0 || doctorId <= 0)
            {
                return new ErrorDataResult<Object>("Eksik parametreler.");
            }
            var result = await ımageRepository.LabeledImages(folderId, doctorId);
            if (result is null)
            {
                return new ErrorDataResult<Object>("Etiketlenmiş fotoğraf bulunamadı.");
            }
            return new SuccessDataResult<Object>(result,"Etiketli fotoğraflar başarıyla getirildi.");
        }

        public async Task<IDataResult<Object>> MissingFolder(int folderId, string folderPath)
        {
            if(folderId<=0 || folderPath is null)
            {
                return new ErrorDataResult<Object>("Eksik parametreler.");
            }
            await ımageRepository.MissingFolder(folderId, folderPath);
            await unitOfWork.SaveChangesAsync();
            return new SuccessDataResult<Object>("Eksik klasör bilgisi başarıyla kaydedildi.");
        }

        public async Task<IDataResult<Object>> SaveTags(List<EtiketSecimDto> secimler)
        {
            if(secimler is null)
            {
                return new ErrorDataResult<Object>("Kaydedilecek etiket bulunamadi.");
            }

            await ımageRepository.SaveTags(secimler, doctorId);
            await unitOfWork.SaveChangesAsync();
            return new SuccessDataResult<Object>("Etiketler başarıyla kaydedildi.");
        }

        public async Task<IDataResult<Object>> Tags()
        {
            var result = await ımageRepository.Tags();
            return new SuccessDataResult<Object>(result);
        }
    }
}
