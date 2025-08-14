using App.Repositories.Associations;

namespace App.Repositories.Entities
{
    public class BreastBirads
    {
        public int Id { get; set; }
        public string? CategoryName { get; set; }

        public ICollection<BiradsDensity> BiradsDensities { get; set; } = default!;
    }
}
