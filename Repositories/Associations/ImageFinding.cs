using App.Repositories.Entities;
using System.ComponentModel.DataAnnotations;

namespace App.Repositories.Associations
{
    public class ImageFinding
    {
        [Key]
        public int Id { get; set; }

        public int ImageId { get; set; }
        public Image Image { get; set; } = default!;

        public int FindingCategoriesId { get; set; } 
        public FindingCategories FindingCategories { get; set; } = default!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!;
    }
}
