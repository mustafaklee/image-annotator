using App.Repositories.Results;

namespace App.Services
{
    public interface IStatsService
    {
        Task<IDataResult<object>> AssignedFoldersAsync();
        Task<IDataResult<object>> BiradsCategoryAsync();
        Task<IDataResult<object>> DoctorBiradsCategoryAsync();
        Task<IDataResult<object>> FindingCategoryAsync();
        Task<IDataResult<object>> DoctorFindingCategoryAsync();
        Task<IDataResult<object>> DoctorFindingCountAsync();
        Task<IDataResult<object>> CreateCsvAsync(int doctorId, int folderLimit);
        Task<IDataResult<object>> ConflictedBiradsAnnotationsAsync();
        Task<IDataResult<object>> DoctorStatsAsync(string email);
    }
}

