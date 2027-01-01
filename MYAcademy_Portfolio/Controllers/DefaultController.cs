using System.IO; // [EKLENDİ] Path ve File işlemleri için
using System.Linq; // [EKLENDİ] ModelState hata birleştirme için
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context; // [EKLENDİ]
using MYAcademy_Portfolio.Entities; // [EKLENDİ]

namespace MYAcademy_Portfolio.Controllers
{
    public class DefaultController : Controller
    {
        private readonly PortfolioContext _context; // [EKLENDİ]

        public DefaultController(PortfolioContext context) // [EKLENDİ]
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet] // [EKLENDİ] 04 | CV İndir aksiyonu
        public IActionResult DownloadCv()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cv", "Omer-Can-Gokkaya-CV.pdf");

            if (!System.IO.File.Exists(filePath))
                return NotFound("CV dosyası bulunamadı.");

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/pdf", "Omer-Can-Gokkaya-CV.pdf");
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // [CASE DIŞI / KONTROL] Formda @Html.AntiForgeryToken() yoksa 400 döner; istersen kaldırabiliriz
        public IActionResult SendMessage(Message message) // [EKLENDİ] Case 01 vitrin iletişim kaydı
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
