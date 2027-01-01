using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly PortfolioContext _context;

        public AboutController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> AboutList()
        {
            var value = await _context.Abouts.FirstOrDefaultAsync() ?? new About();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AboutList(About about)
        {
            if (!ModelState.IsValid)
            {
                return View(about);
            }

            if (about.AboutId == 0)
            {
                await _context.Abouts.AddAsync(about);
            }
            else
            {
                var existing = await _context.Abouts.FirstOrDefaultAsync(x => x.AboutId == about.AboutId);
                if (existing == null)
                {
                    return NotFound();
                }

                existing.NameSurname = about.NameSurname;
                existing.JobTitle = about.JobTitle;
                existing.Location = about.Location;
                existing.Expert = about.Expert;
                existing.Email = about.Email;
                existing.Description = about.Description;
                existing.OpenToWork = about.OpenToWork;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hakkımda bilgileri güncellendi.";
            return RedirectToAction(nameof(AboutList));
        }
    }
}
