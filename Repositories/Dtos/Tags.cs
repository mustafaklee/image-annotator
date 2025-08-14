namespace App.Repositories.Dtos
{
    public class Tags
    {
        public int breast_birads { get; set; }
        public List<int>? finding_categories { get; set; }
        public int density { get; set; }
    }
}
