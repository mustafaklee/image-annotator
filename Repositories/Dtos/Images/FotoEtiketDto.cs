namespace App.Repositories.Dtos.Images
{
    public class FotoEtiketDto
    {
        public List<FotoDto> Fotograflar { get; set; } = default!;
        public List<EtiketDto> Etiketler { get; set; } = default!;
        public List<EtiketDto> hasEtiket { get; set; } = default!;
    }
}
