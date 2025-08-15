using App.Repositories.Dtos.Images;
using App.Repositories.Entities;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using WebAPI.Models.Dtos.StatsDtos;

namespace App.Repositories
{
    public class StatsRepository : IStatsRepository
    {
        private readonly AppDbContext appDbContext;

        public StatsRepository(AppDbContext context)
        {
            appDbContext = context;
        }
        public async ValueTask<object> AssignedFolders()
        {
            var result = await appDbContext.FolderDoctorEntities
                    .GroupBy(fde => new { fde.DoctorId, fde.Doctor.Email })
                    .Select(g => new AssignedFolderDto
                    {
                        DoctorId = g.Key.DoctorId,
                        DoctorEmail = g.Key.Email,
                        AssignedFolderCount = g.Count()
                    })
                    .OrderByDescending(x => x.AssignedFolderCount)
                    .ToListAsync();

            return result;
        }
        // g.Key.Value
        public async ValueTask<object> BiradsCategory()
        {
            var result = await appDbContext.BreastBiradsEntities
                    .GroupBy(bbe => bbe.BreastBiradsId)
                    .Select(g => new BiradsCategoryDto
                    {
                        BreastBiradsId = g.Key,
                        Count = g.Count()
                    })
                    .OrderBy(b => b.BreastBiradsId)
                    .ToListAsync();

            return result;
        }
        //burdan bisi sildim.
        public async ValueTask<object> ConflictedBiradsAnnotations()
        {
            var result = await appDbContext.BreastBiradsEntities
                    .Join(appDbContext.BreastBiradsEntities,
                          e1 => e1.ImageId,
                          e2 => e2.ImageId,
                          (e1, e2) => new { e1, e2 })
                    .Where(x => x.e1.DoctorId < x.e2.DoctorId && x.e1.BreastBiradsId != x.e2.BreastBiradsId)
                    .Select(x => new ConflictedBiradsDto
                    {
                        ImageId = x.e1.Image.Id,
                        FotografPath = x.e1.Image.FotografPath,
                        FolderPath = x.e1.Image.Folder.FolderPath,
                        Doctor1Email = x.e1.Doctor.UserName,
                        Doctor1Birads = x.e1.BreastBirads.CategoryName,
                        Doctor2Email = x.e2.Doctor.UserName,
                        Doctor2Birads = x.e2.BreastBirads.CategoryName
                    })
                    .Distinct()
                    .ToListAsync();
            return result;
        }

        public async ValueTask<object> CreateCSV(int doctorId, int folderLimit)
        {
            var query = @"
                SELECT 
                    f.FolderPath AS StudyId, 
                    i.FotografPath AS ImageId,
                    i.Width AS Width,
                    i.Height AS Height,
                    l.laterality_name AS Laterality, 
                    vp.view_position_name AS ViewPosition, 
                    bb.CategoryName AS BreastBirads,
                    d.DensityName AS DensityName,
                    GROUP_CONCAT(fc.CategoryName ORDER BY fc.CategoryName ASC) AS FindingCategories
                    FROM 
                        Folder f
                    JOIN (
                        SELECT DISTINCT f2.Id
                        FROM Folder f2
                        JOIN Image i2 ON f2.Id = i2.FolderId
                        JOIN BreastBiradsEntities bbe2 ON i2.Id = bbe2.ImageId AND bbe2.DoctorId = @doctorId
                        JOIN FindingCategoriesEntities fce2 ON i2.Id = fce2.ImageId AND fce2.DoctorId = @doctorId
                        WHERE f2.isFail = 0
                        LIMIT @folderLimit
                    ) AS limitedFolders ON f.Id = limitedFolders.Id
                    JOIN Image i ON f.Id = i.FolderId
                    JOIN laterality l ON i.laterality_id = l.id
                    JOIN view_position vp ON i.view_position_id = vp.id
                    JOIN BreastBiradsEntities bbe ON i.Id = bbe.ImageId AND bbe.DoctorId = @doctorId
                    JOIN BreastBirads bb ON bbe.BreastBiradsId = bb.Id
                    JOIN Density d ON bbe.DensityId = d.Id
                    JOIN FindingCategoriesEntities fce ON i.Id = fce.ImageId AND fce.DoctorId = @doctorId
                    JOIN FindingCategories fc ON fce.FindingCategoriesId = fc.Id
                    GROUP BY 
                        f.FolderPath, 
                        i.FotografPath, 
                        i.Width,
                        i.Height,
                        l.laterality_name, 
                        vp.view_position_name, 
                        bb.CategoryName, 
                        d.DensityName
                    ORDER BY 
                        f.FolderPath, 
                        i.FotografPath;
                ";

            var result = new List<LabeledImageDto>();

            using var connection = appDbContext.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.Add(new MySqlParameter("@doctorId", doctorId));
            command.Parameters.Add(new MySqlParameter("@folderLimit", folderLimit));

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new LabeledImageDto
                {
                    StudyId = reader.GetString(0),
                    ImageId = reader.GetString(1),
                    Width = reader.GetInt16(2),
                    Height = reader.GetInt16(3),
                    Laterality = reader.GetString(4),
                    ViewPosition = reader.GetString(5),
                    BreastBirads = reader.GetString(6),
                    DensityName = reader.GetString(7),
                    FindingCategories = reader.GetString(8)
                });
            }

            return result;
        }

        public async ValueTask<object> DoctorBiradsCategory()
        {
            var result = await appDbContext.Set<Doctor>()
                    .SelectMany(d => d.BiradsDensities)
                    .GroupBy(bbe => new { bbe.BreastBiradsId, bbe.Doctor.Email })
                    .Select(g => new DoctorBiradsCategoryDto
                    {
                        DoctorEmail = g.Key.Email,
                        BreastBiradsId = (int)g.Key.BreastBiradsId,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.DoctorEmail)
                    .ThenBy(x => x.BreastBiradsId)
                    .ToListAsync();

            return result;
        }

        public async ValueTask<object> DoctorFindingCategory()
        {

            var result = await appDbContext.Set<Doctor>()
                    .SelectMany(d => d.ImageFindings)
                    .GroupBy(fce => new { fce.Doctor.Email, fce.FindingCategoriesId })
                    .Select(g => new DoctorFindingCategoryDto
                    {
                        DoctorEmail = g.Key.Email,
                        FindingCategoriesId = g.Key.FindingCategoriesId,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.DoctorEmail)
                    .ThenBy(x => x.FindingCategoriesId)
                    .ToListAsync();
            return result;
            
        }

        public async ValueTask<object> DoctorFindingCount()
        {
            var result = await appDbContext.Set<Doctor>()
                    .SelectMany(d => d.ImageFindings)
                    .GroupBy(fce => new { fce.DoctorId, fce.Doctor.Email })
                    .Select(g => new DoctorFindingCountDto
                    {
                        DoctorId = g.Key.DoctorId,
                        DoctorEmail = g.Key.Email,
                        FindingCount = g.Count()
                    })
                    .OrderByDescending(x => x.FindingCount)  // En fazla bulguya sahip doktorları sıralıyoruz
                    .ToListAsync();
            return result;
        }

        public async ValueTask<object> DoctorStats(string email)
        {
            var doctor =await appDbContext.Set<Doctor>()
                    .Include(d => d.FolderDoctors)
                        .ThenInclude(fde => fde.Folder)
                            .ThenInclude(f => f.Image)
                    .Include(d => d.BiradsDensities)
                    .FirstOrDefaultAsync(d => d.Email == email);

            var assignedFolders = doctor.FolderDoctors
                .Where(fde => fde.Folder.isFail != 1)
                .Select(fde => fde.Folder)
                .Distinct()
                .ToList();

            var assignedFolderCount = assignedFolders.Count;

            var labeledFolderCount = assignedFolders
                .Where(folder =>
                    folder.Image.Any(img =>
                        doctor.BiradsDensities.Any(b => b.ImageId == img.Id)))
                .Count();

            var pendingCount = assignedFolderCount - labeledFolderCount;

            var result = new DoctorStatisticsDto
            {
                Email = doctor.Email,
                Toplam = assignedFolderCount,
                Etiketlenmis = labeledFolderCount,
                Bekleyen = pendingCount
            };

            return result;
        }

        public async ValueTask<object> FindingCategory()
        {
            var result = await appDbContext.FindingCategoriesEntities
                    .GroupBy(fce => fce.FindingCategoriesId)
                    .Select(g => new FindingCategoryDto
                    {
                        FindingCategoriesId = g.Key,
                        Frequency = g.Count()
                    })
                    .OrderByDescending(f => f.Frequency)
                    .ToListAsync();

            return result;
        }
    }
}
