namespace App.Repositories.Dtos.Images
{
    public class FolderFotoDto
    {
        public int FolderId { get; set; }
        public string? FolderPath { get; set; }
        public int PatientAge { get; set; }
        public int isFail { get; set; }
        public List<FotoDto> Fotograflar { get; set; } = default!;
    }
}
