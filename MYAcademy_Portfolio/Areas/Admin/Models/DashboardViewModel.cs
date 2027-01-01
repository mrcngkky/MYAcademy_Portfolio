using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        public int TotalProjectCount { get; set; }
        public int ActiveProjectCount { get; set; }
        public int SkillCount { get; set; }
        public int ExperienceCount { get; set; }
        public int EducationCount { get; set; }
        public int CategoryCount { get; set; }
        public int TotalMessageCount { get; set; }
        public int ReadMessageCount { get; set; }
        public int UnreadMessageCount { get; set; }

        public List<Message> LastMessages { get; set; } = new();
        public List<Project> LastProjects { get; set; } = new();
        public List<CategorySummary> CategorySummaries { get; set; } = new();
    }

    public class CategorySummary
    {
        public string CategoryName { get; set; } = string.Empty;
        public int ProjectCount { get; set; }
    }
}
