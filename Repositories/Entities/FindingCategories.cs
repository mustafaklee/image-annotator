
using App.Repositories.Associations;

namespace App.Repositories.Entities
{
    public class FindingCategories
    {
        public int Id { get; set; }
        public string? CategoryName { get; set; }
        public ICollection<ImageFinding> ImageFindings { get; set; } = default!;
    }
}
