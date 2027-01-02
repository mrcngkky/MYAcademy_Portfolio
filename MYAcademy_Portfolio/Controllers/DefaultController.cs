using System.IO; 
using System.Linq; 
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities; 

namespace MYAcademy_Portfolio.Controllers
{
    public class DefaultController : Controller
    {
        private readonly PortfolioContext _context;

        public DefaultController(PortfolioContext context) 
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet] 
        public IActionResult DownloadCv()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cv", "Omer-Can-Gokkaya-CV.pdf");

            if (!System.IO.File.Exists(filePath))
                return NotFound("CV dosyası bulunamadı.");

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/pdf", "Omer-Can-Gokkaya-CV.pdf");
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public IActionResult SendMessage(Message message) 
        {
            if (!ModelState.IsValid)
            {
                TempData["MessageError"] = string.Join(" ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

                return Redirect(Url.Action("Index", "Default") + "#contact");
            }

            message.SendDate = DateTime.Now;
            message.IsRead = false;
            _context.Messages.Add(message);
            _context.SaveChanges();

            TempData["MessageSuccess"] = "Mesajınız başarıyla iletildi! Teşekkür ederiz.";
            return Redirect(Url.Action("Index", "Default") + "#contact");
        }
    }
}
