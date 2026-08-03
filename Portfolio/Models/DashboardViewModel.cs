using Portfolio.Data.Entities;

namespace Portfolio.Models
{
    public class DashboardViewModel
    {
        public int TotalProjectCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public List<UserMessage> LastMessages { get; set; }
        public int TotalMessages { get; set; }
        public int TotalTechStack {  get; set; }
        public List<Project> LastProjects { get; set; }
    }
}
