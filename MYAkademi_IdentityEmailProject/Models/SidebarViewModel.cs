using MYAkademi_IdentityEmailProject.Entities;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class SidebarViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
        public int TrashCount { get; set; }
        public int DraftCount { get; set; }
    }
}