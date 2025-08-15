namespace WebAPI.Models.Dtos.StatsDtos
{
    public class LabeledImageDto
    {
        public string StudyId { get; set; }
        public string ImageId { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string Laterality { get; set; }
        public string ViewPosition { get; set; }
        public string BreastBirads { get; set; }
        public string DensityName { get; set; }
        public string FindingCategories { get; set; }
    }

}
