namespace WebAPI.Models.Dtos.StatsDtos
{
    public class DoctorFindingCategoryDto
    {
        public string DoctorEmail { get; set; }
        public int FindingCategoriesId { get; set; }
        public int Count { get; set; }
    }
}
