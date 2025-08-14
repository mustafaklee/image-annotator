namespace App.Repositories.Entities
{
    public class Laterality
    {
        public int id { get; set; }
        public string? laterality_name { get; set; }
        public ICollection<Image> Image { get; set; } = default!;
    }
}
