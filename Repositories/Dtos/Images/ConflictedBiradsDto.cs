namespace App.Repositories.Dtos.Images
{
    public class ConflictedBiradsDto
    {
        public int ImageId { get; set; }
        public string? FolderPath { get; set; }
        public string? FotografPath { get; set; }
        public string? Doctor1Email { get; set; }
        public string? Doctor1Birads { get; set; }
        public string? Doctor2Email { get; set; }
        public string? Doctor2Birads { get; set; }
    }

}
