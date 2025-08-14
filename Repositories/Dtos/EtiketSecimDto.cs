using System.Text.Json.Serialization;

namespace App.Repositories.Dtos
{
    public class EtiketSecimDto
    {
        [JsonPropertyName("image_id")]
        public int ImageId { get; set; }

        [JsonPropertyName("breast_birads")]
        public int BreastBirads { get; set; }

        [JsonPropertyName("Density")]

        public int Density { get; set; }

        [JsonPropertyName("finding_categories")]
        public List<int> FindingCategories { get; set; } = new();
    }

}
