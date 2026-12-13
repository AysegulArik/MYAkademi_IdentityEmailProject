using MYAkademi_IdentityEmailProject.Entities;

namespace MYAkademi_IdentityEmailProject.Models
{
    public class CategoryStat
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
    }

    public class DashboardViewModel
    {
        public string FirstName { get; set; } = "";

        public int InboxCount { get; set; }
        public int SentCount { get; set; }
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
        public int DraftCount { get; set; }
        public int TodayCount { get; set; }

        public List<Message> LastMessages { get; set; } = new();
        public List<CategoryStat> Categories { get; set; } = new();

        
        public List<string> TrafficLabels { get; set; } = new();
        public List<int> TrafficReceived { get; set; } = new();
        public List<int> TrafficSent { get; set; } = new();
    }
}