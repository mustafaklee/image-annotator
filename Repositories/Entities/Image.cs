using App.Repositories.Associations;
using System.ComponentModel.DataAnnotations;

namespace App.Repositories.Entities
{
    public class Image
    {
        [Key]
        public int Id { get; set; }
        public string? FotografPath { get; set; }
        public int FolderId { get; set; }
        public Folder Folder { get; set; } = default!;

        public int laterality_id { get; set; }
        public Laterality laterality { get; set; } = default!;

        public int view_position_id { get; set; }
        public ViewPosition view_Position { get; set; } = default!;
        public ICollection<BiradsDensity> BiradsDensities { get; set; } = default!;
        public ICollection<ImageFinding> ImageFindings { get; set; } = default!;
    }
}
