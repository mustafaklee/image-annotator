namespace App.Repositories
{
    public interface IStatsRepository
    {
        ValueTask<object> AssignedFolders();
        ValueTask<object> BiradsCategory();

        ValueTask<object> DoctorBiradsCategory();

        ValueTask<object> FindingCategory();

        ValueTask<object> DoctorFindingCategory();

        ValueTask<object> DoctorFindingCount();

        ValueTask<object> CreateCSV(int doctorId,int folderLimit);
        ValueTask<object> ConflictedBiradsAnnotations();
        ValueTask<object> DoctorStats(string email);


    }
}
