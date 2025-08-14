
using App.Repositories.Associations;

namespace App.Repositories.Entities
{
    public class Density
    {
        public int Id { get; set; }
        public string? DensityName { get; set; }
        public ICollection<BiradsDensity> BiradsDensities { get; set; } = default!;
    }
}
