using App.Repositories.Associations;
using App.Repositories.Dtos;
using App.Repositories.Dtos.Images;
using Microsoft.EntityFrameworkCore;

namespace App.Repositories
{
    public class ImageRepository : IImageRepository
    {
        private readonly AppDbContext appDbContext;

        public ImageRepository(AppDbContext context)
        {
            appDbContext = context;
        }

        public static string baseUrl = "https://mammo.b-cdn.net/";
        public async ValueTask<Object> Images(int doctorId,int page = 1, int pageSize = 40)
        {
            int skip = (page - 1) * pageSize;

            var noTagsFolder = await appDbContext.Image
                .Where(img =>
                    img.Folder.FolderDoctors.Any(fd => fd.DoctorId == doctorId) &&
                    !img.ImageFindings.Any(fd => fd.DoctorId == doctorId) &&
                    !img.BiradsDensities.Any(fd => fd.DoctorId == doctorId))
                .Select(img => new
                {
                    img.FolderId,
                    img.Folder.FolderPath,
                    img.Folder.patient_age,
                    img.Folder.isFail
                })
                .Distinct()
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            var foldersId = noTagsFolder.Select(x => x.FolderId).ToList();

            var folderImages = await appDbContext.Image
                .Where(img =>
                    foldersId.Contains(img.FolderId) &&
                    img.Folder.FolderDoctors.Any(fd => fd.DoctorId == doctorId) &&
                    !img.ImageFindings.Any(fd => fd.DoctorId == doctorId) &&
                    !img.BiradsDensities.Any(fd => fd.DoctorId == doctorId))
                .Select(img => new
                {
                    img.FolderId,
                    img.Folder.FolderPath,
                    img.Folder.patient_age,
                    img.Folder.isFail,
                    Foto = new FotoDto
                    {
                        Id = img.Id,
                        Path = $"{baseUrl}/{img.Folder.FolderPath}/{img.FotografPath}",
                        laterality_id = img.laterality_id,
                        view_Position = img.view_position_id
                    }
                })
                .AsNoTracking()
                .ToListAsync();

            // 3. Adım: FolderFotoDto haline getir
            var result = folderImages
                .GroupBy(x => new { x.FolderId, x.FolderPath, x.patient_age, x.isFail })
                .Where(g => g.Count() >= 2)
                .Select(g => new FolderFotoDto
                {
                    FolderId = g.Key.FolderId,
                    FolderPath = g.Key.FolderPath,
                    PatientAge = g.Key.patient_age,
                    isFail = g.Key.isFail,
                    Fotograflar = g.Select(x => x.Foto).ToList()
                })
                .ToList();
            return result;
        }


        public async ValueTask MissingFolder(int folderId, string folderPath)
        {
            var folder = await appDbContext.Folder
                .FirstOrDefaultAsync(f => f.Id == folderId && f.FolderPath == folderPath);

            bool hasError = true;

            folder.isFail = hasError ? 1 : 0;
        }

        public async ValueTask SaveTags(List<EtiketSecimDto> secimler,int doctorId)
        {
            foreach (var secim in secimler)
            {
                // Check if the image exists in the database , if exists update image 
                var oldBirads = appDbContext.BreastBiradsEntities
                    .Where(b => b.ImageId == secim.ImageId && b.DoctorId == doctorId);
                appDbContext.BreastBiradsEntities.RemoveRange(oldBirads);
                var oldFindings = appDbContext.FindingCategoriesEntities
                    .Where(fc => fc.ImageId == secim.ImageId && fc.DoctorId == doctorId);
                appDbContext.FindingCategoriesEntities.RemoveRange(oldFindings);


                if (secim.BreastBirads > 0)
                {
                    await appDbContext.BreastBiradsEntities.AddAsync(new BiradsDensity
                    {
                        ImageId = secim.ImageId,
                        BreastBiradsId = secim.BreastBirads,
                        DoctorId = doctorId,
                        DensityId = secim.Density
                    });
                }

                foreach (var categoryId in secim.FindingCategories.Distinct())
                {
                    await appDbContext.FindingCategoriesEntities.AddAsync(new ImageFinding
                    {
                        ImageId = secim.ImageId,
                        FindingCategoriesId = categoryId,
                        DoctorId = doctorId
                    });
                }
            }
        }

        public async ValueTask<Object> Tags()
        {
            var breastTags = await appDbContext.BreastBirads
                    .Select(b => new
                    {
                        Id = b.Id,
                        EtiketAd = b.CategoryName
                    }).ToListAsync();

            var findingTags = await appDbContext.FindingCategories
                .Select(f => new
                {
                    Id = f.Id,
                    EtiketAd = f.CategoryName
                }).ToListAsync();

            var densityTags = await appDbContext.Density
                .Select(f => new
                {
                    Id = f.Id,
                    EtiketAd = f.DensityName
                }).ToListAsync();

            var result = new
            {
                BreastBirads = breastTags,
                FindingCategories = findingTags,
                Density = densityTags
            };
            return result;
        }

        public async ValueTask<object> LabeledFolders(int doctorId,int page,int pageSize)
        {
            int skip = (page - 1) * pageSize;
            var labeledFolderInfos = await appDbContext.Image
            .Where(img => (img.BiradsDensities.Any(fd => fd.DoctorId == doctorId) ||
            img.ImageFindings.Any(fd => fd.DoctorId == doctorId)) && 
            (img.Folder.FolderDoctors.Any(fd => fd.DoctorId == doctorId)))
            .Select(img => new
            {
                img.FolderId,
                img.Folder.FolderPath,
                img.Folder.isFail
            })
            .Distinct()
            .AsNoTracking()
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

            var result = labeledFolderInfos
                .GroupBy(x => new { x.FolderId, x.FolderPath, x.isFail })
                .Select(g => new FolderFotoDto
                {
                    FolderId = g.Key.FolderId,
                    FolderPath = g.Key.FolderPath,
                    isFail = g.Key.isFail

                })
                .ToList();
            return result;
        }

        public async  ValueTask<object> LabeledImages(int folderId,int doctorId)
        {
            var labeledPhotos = await appDbContext.Image
                    .Where(img =>
                        img.FolderId == folderId &&
                        img.Folder.FolderDoctors.Any(fd => fd.DoctorId == doctorId) &&
                        (img.BiradsDensities.Any(fd => fd.DoctorId == doctorId) ||
                        img.ImageFindings.Any(fd => fd.DoctorId == doctorId)))
                    .Select(img => new
                    {
                        img.Id,
                        img.FolderId,
                        img.Folder.FolderPath,
                        img.Folder.patient_age,
                        img.FotografPath,
                        img.laterality_id,
                        img.view_position_id,

                        Birads = img.BiradsDensities
                                    .Where(b => b.DoctorId == doctorId)
                                    .OrderBy(b => b.Id)
                                    .Select(b => (int?)b.BreastBiradsId)
                                    .FirstOrDefault(),

                        Density = img.BiradsDensities
                                    .Where(b => b.DoctorId == doctorId)
                                    .OrderBy(b => b.Id)
                                    .Select(b => (int?)b.DensityId)
                                    .FirstOrDefault(),

                        FindingCats = img.ImageFindings
                                         .Where(b => b.DoctorId == doctorId)
                                         .Select(fc => fc.FindingCategoriesId)
                    })
                    .AsNoTracking()
                    .ToListAsync();

            var first = labeledPhotos.First();

            var result = new FolderFotoDto
            {
                FolderId = first.FolderId,
                FolderPath = first.FolderPath,
                PatientAge = first.patient_age,
                Fotograflar = labeledPhotos.Select(p => new FotoDto
                {
                    Id = p.Id,
                    Path = $"{baseUrl}/{p.FolderPath}/{p.FotografPath}",
                    laterality_id = p.laterality_id,
                    view_Position = p.view_position_id,
                    tags = new Tags
                    {
                        breast_birads = p.Birads ?? 0,
                        finding_categories = p.FindingCats.ToList(),
                        density = p.Density ?? 0,
                    }
                }).ToList()
            };
            return result;
        }

        public async ValueTask<object> FailFolders(int page, int pageSize)
        {
            int skip = (page - 1) * pageSize;
            var labeledFolderInfos = await appDbContext.Image
            .Where(img => img.Folder.isFail == 1)
            .Select(img => new
            {
                img.FolderId,
                img.Folder.FolderPath,
                img.Folder.isFail
            })
            .Distinct()
            .AsNoTracking()
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

            var result = labeledFolderInfos
                .GroupBy(x => new { x.FolderId, x.FolderPath, x.isFail })
                .Select(g => new FolderFotoDto
                {
                    FolderId = g.Key.FolderId,
                    FolderPath = g.Key.FolderPath,
                    isFail = g.Key.isFail

                })
                .ToList();
            return result;
        }
    }
}
