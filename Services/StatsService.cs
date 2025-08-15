using App.Repositories.Results;
using App.Repositories;

namespace App.Services
{
    public class StatsService(IStatsRepository statsRepository):IStatsService
    {
        public async Task<IDataResult<object>> AssignedFoldersAsync()
        {
            var result = await statsRepository.AssignedFolders();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Atanmış klasör bulunamadı.");
            return new SuccessDataResult<object>(result, "Atanmış klasörler başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> BiradsCategoryAsync()
        {
            var result = await statsRepository.BiradsCategory();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("BIRADS kategorisi bulunamadı.");
            return new SuccessDataResult<object>(result, "BIRADS kategorileri başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> DoctorBiradsCategoryAsync()
        {
            var result = await statsRepository.DoctorBiradsCategory();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Doktor BIRADS kategorisi bulunamadı.");
            return new SuccessDataResult<object>(result, "Doktor BIRADS kategorileri başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> FindingCategoryAsync()
        {
            var result = await statsRepository.FindingCategory();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Bulgu kategorisi bulunamadı.");
            return new SuccessDataResult<object>(result, "Bulgu kategorileri başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> DoctorFindingCategoryAsync()
        {
            var result = await statsRepository.DoctorFindingCategory();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Doktor bulgu kategorisi bulunamadı.");
            return new SuccessDataResult<object>(result, "Doktor bulgu kategorileri başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> DoctorFindingCountAsync()
        {
            var result = await statsRepository.DoctorFindingCount();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Doktor bulgu sayısı bulunamadı.");
            return new SuccessDataResult<object>(result, "Doktor bulgu sayısı başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> CreateCsvAsync(int doctorId, int folderLimit)
        {
            if (doctorId <= 0 || folderLimit <= 0)
                return new ErrorDataResult<object>("Eksik veya hatalı parametreler.");

            var result = await statsRepository.CreateCSV(doctorId, folderLimit);

            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("CSV oluşturulamadı.");
            return new SuccessDataResult<object>(result, "CSV başarıyla oluşturuldu.");
        }

        public async Task<IDataResult<object>> ConflictedBiradsAnnotationsAsync()
        {
            var result = await statsRepository.ConflictedBiradsAnnotations();
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Çakışan BIRADS anotasyonu bulunamadı.");
            return new SuccessDataResult<object>(result, "Çakışan BIRADS anotasyonları başarıyla getirildi.");
        }

        public async Task<IDataResult<object>> DoctorStatsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new ErrorDataResult<object>("Eksik parametre: email.");

            var result = await statsRepository.DoctorStats(email);
            if (IsNullOrEmpty(result))
                return new ErrorDataResult<object>("Doktor istatistikleri bulunamadı.");
            return new SuccessDataResult<object>(result, "Doktor istatistikleri başarıyla getirildi.");
        }
        private static bool IsNullOrEmpty(object obj)
        {
            if (obj is null) return true;

            if (obj is string s)
                return string.IsNullOrWhiteSpace(s);

            if (obj is System.Collections.IEnumerable e)
            {
                var enumerator = e.GetEnumerator();
                try
                {
                    return !enumerator.MoveNext();
                }
                finally
                {
                    (enumerator as System.IDisposable)?.Dispose();
                }
            }
            return false;
        }
    
}
}
