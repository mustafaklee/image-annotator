using App.Repositories.Associations;
using Microsoft.AspNetCore.Identity;

namespace App.Repositories.Entities
{
    public class Doctor:IdentityUser<int>
    {
        public ICollection<FolderDoctor> FolderDoctors { get; set; } = new List<FolderDoctor>();
        public ICollection<ImageFinding> ImageFindings { get; set; } = new List<ImageFinding>();
        public ICollection<BiradsDensity> BiradsDensities { get; set; } = new List<BiradsDensity>();
    }
}
