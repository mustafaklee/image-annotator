using App.Repositories.Associations;
using System.ComponentModel.DataAnnotations;

namespace App.Repositories.Entities
{
    public class Folder
    {
        public int Id { get; set; }
        public string? FolderPath { get; set; }
        public int patient_age { get; set; }
        public int isFail { get; set; }
        public ICollection<Image> Image { get; set; } = default!;

        public ICollection<FolderDoctor> FolderDoctors { get; set; } = new List<FolderDoctor>();
    }
}
