using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController : Controller
    {
        private readonly PortfolioContext _context;

        public ProjectController(PortfolioContext context)
        {
            _context = context;
        }

        private void LoadCategories(int? selectedId = null)
        {
            var categories = _context.Categories.ToList();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", selectedId);
        }

        public IActionResult ProjectList()
        {
            var values = _context.Projects
                .Include(x => x.Category)
                .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateProject()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        public IActionResult CreateProject(Project project)
        {
            project.CoverImageUrl ??= string.Empty;
            project.GithubUrl ??= string.Empty;

            _context.Projects.Add(project);
            _context.SaveChanges();
            return RedirectToAction("ProjectList");
        }

        [HttpGet]
        public IActionResult UpdateProject(int id)
        {
            var value = _context.Projects.Find(id);
            if (value == null)
                return NotFound();

            LoadCategories(value.CategoryId);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateProject(Project project)
        {
            project.CoverImageUrl ??= string.Empty;
            project.GithubUrl ??= string.Empty;

            _context.Projects.Update(project);
            _context.SaveChanges();
            return RedirectToAction("ProjectList");
        }

        public IActionResult DeleteProject(int id)
        {
            var value = _context.Projects.Find(id);
            if (value != null)
            {
                _context.Projects.Remove(value);
                _context.SaveChanges();
            }
            return RedirectToAction("ProjectList");
        }
    }
}
