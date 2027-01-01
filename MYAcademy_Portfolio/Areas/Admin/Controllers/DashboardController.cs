using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Areas.Admin.Models;
using MYAcademy_Portfolio.Context;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly PortfolioContext _context;

        public DashboardController(PortfolioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalMessages = await _context.Messages.CountAsync();
            var readMessages = await _context.Messages.CountAsync(x => x.IsRead);
            var totalProjects = await _context.Projects.CountAsync();

            var model = new DashboardViewModel
            {
                TotalProjectCount = totalProjects,
                ActiveProjectCount = totalProjects,
                SkillCount = await _context.Skills.CountAsync(),
                ExperienceCount = await _context.Experiences.CountAsync(),
                EducationCount = await _context.Educations.CountAsync(),
                CategoryCount = await _context.Categories.CountAsync(),
                TotalMessageCount = totalMessages,
                ReadMessageCount = readMessages,
                UnreadMessageCount = totalMessages - readMessages,

                LastMessages = await _context.Messages
                    .OrderByDescending(x => x.SendDate)
                    .Take(5)
                    .ToListAsync(),

                LastProjects = await _context.Projects
                    .Include(x => x.Category)
                    .OrderByDescending(x => x.ProjectId)
                    .Take(3)
                    .ToListAsync(),

                CategorySummaries = await _context.Projects
                    .Include(x => x.Category)
                    .GroupBy(x => x.Category != null ? x.Category.CategoryName : "Kategorisiz")
                    .Select(g => new CategorySummary
                    {
                        CategoryName = g.Key,
                        ProjectCount = g.Count()
                    })
                    .OrderByDescending(x => x.ProjectCount)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
