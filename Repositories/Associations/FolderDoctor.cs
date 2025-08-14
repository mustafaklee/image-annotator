using App.Repositories.Entities;

namespace App.Repositories.Associations
{
    public class FolderDoctor
    {
        public int Id { get; set; }
        public int FolderId { get; set; }
        public Folder Folder { get; set; } = default!;
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!;
    }
}
