using App.Repositories.Entities;
using System.ComponentModel.DataAnnotations;

namespace App.Repositories.Associations
{
    public class BiradsDensity
    {
        [Key]
        public int Id { get; set; }

        public int ImageId { get; set; }
        public Image Image { get; set; } = default!;

        public int BreastBiradsId { get; set; }
        public BreastBirads BreastBirads { get; set; }= default!;


        public int DensityId { get; set; }
        public Density Density { get; set; } = default!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }= default!;
    }
}
