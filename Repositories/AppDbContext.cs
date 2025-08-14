using App.Repositories.Associations;
using App.Repositories.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.Repositories
{   //burdaki options'a appsettings.json'daki connection string gelecek
    public class AppDbContext:IdentityDbContext<Doctor, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Image> Image { get; set; }
        public DbSet<BreastBirads> BreastBirads { get; set; }
        public DbSet<Density> Density { get; set; }
        public DbSet<BiradsDensity> BreastBiradsEntities { get; set; }
        public DbSet<FindingCategories> FindingCategories { get; set; }
        public DbSet<Folder> Folder { get; set; }
        public DbSet<FolderDoctor> FolderDoctorEntities { get; set; }
        public DbSet<ImageFinding> FindingCategoriesEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Image>()
                   .HasKey(fe => fe.Id);
            builder.Entity<BreastBirads>()
                       .HasKey(fe => fe.Id);
            builder.Entity<BiradsDensity>()
                       .HasKey(fe => fe.Id);
            builder.Entity<FindingCategories>()
                       .HasKey(fe => fe.Id);
            builder.Entity<ImageFinding>()
                       .HasKey(fe => fe.Id);
            builder.Entity<Folder>()
                       .HasKey(fe => fe.Id);
            builder.Entity<Laterality>()
                       .HasKey(fe => fe.id);
            builder.Entity<ViewPosition>()
                       .HasKey(fe => fe.id);
            builder.Entity<Density>()
                       .HasKey(fe => fe.Id);




            //BiradsDensity
            builder.Entity<BiradsDensity>()
                    .HasOne(fe => fe.Image)
                    .WithMany(ce => ce.BiradsDensities)
                    .HasForeignKey(se => se.ImageId);

            builder.Entity<BiradsDensity>()
                     .HasOne(fe => fe.BreastBirads)
                     .WithMany(ce => ce.BiradsDensities)
                     .HasForeignKey(se => se.BreastBiradsId);

            builder.Entity<BiradsDensity>()
                     .HasOne(fe => fe.Density)
                     .WithMany(ce => ce.BiradsDensities)
                     .HasForeignKey(se => se.DensityId);

            builder.Entity<BiradsDensity>()
                     .HasOne(fe => fe.Doctor)
                     .WithMany(ce => ce.BiradsDensities)
                     .HasForeignKey(se => se.DoctorId);


            //Image
            builder.Entity<Image>()
                       .HasOne(c => c.laterality)
                       .WithMany(l => l.Image)
                       .HasForeignKey(f => f.laterality_id);

            builder.Entity<Image>()
                       .HasOne(f => f.view_Position)
                       .WithMany(vp => vp.Image)
                       .HasForeignKey(f => f.view_position_id);

            builder.Entity<Image>()
                       .HasOne(ce => ce.Folder)
                       .WithMany(s => s.Image)
                       .HasForeignKey(c => c.FolderId);

            //FolderDoctor

            builder.Entity<FolderDoctor>()
                    .HasOne(ce => ce.Folder)
                    .WithMany(m => m.FolderDoctors)
                    .HasForeignKey(k => k.FolderId);
            builder.Entity<FolderDoctor>()
                    .HasOne(ce => ce.Doctor)
                    .WithMany(ı => ı.FolderDoctors)
                    .HasForeignKey(l => l.DoctorId);
        }
    }
}
