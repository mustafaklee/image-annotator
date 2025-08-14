namespace App.Repositories.Entities
{
    public class ViewPosition
    {
        public int id { get; set; }
        public string? view_position_name { get; set; }
        public ICollection<Image> Image { get; set; } = default!;
    }
}
