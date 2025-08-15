namespace App.Repositories.Dtos.Images
{
    public class DoctorStatisticsDto
    {
        public string? Email { get; set; }
        public int Toplam { get; set; }
        public int Etiketlenmis { get; set; }
        public int Bekleyen { get; set; }
    }

}
