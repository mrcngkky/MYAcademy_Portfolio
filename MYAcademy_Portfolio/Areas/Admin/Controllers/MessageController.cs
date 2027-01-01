using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Context;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;
        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        // [CASE 01] Gönderen/konuya göre arama ve tarihe göre sıralama
        public IActionResult MessageList(string? search, string? status, string sort = "newest", int? open = null) // [GÜNCELLENDİ] Varsayılan sort değeri view ile eşleştirildi
        {
            var query = _context.Messages.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x =>
                    x.NameSurname.ToLower().Contains(term) ||
                    x.Email.ToLower().Contains(term) || // [EKLENDİ] E-posta araması
                    x.Subject.ToLower().Contains(term));
            }

            // [EKLENDİ] Okunmamış / Okunmuş durum filtresi
            query = status switch
            {
                "unread" => query.Where(x => !x.IsRead),
                "read" => query.Where(x => x.IsRead),
                _ => query
            };

            // [GÜNCELLENDİ] View'daki "oldest" ve eski "asc" değerlerinin ikisini de destekle
            query = (sort == "oldest" || sort == "asc")
                ? query.OrderBy(x => x.SendDate)
                : query.OrderByDescending(x => x.SendDate);

            ViewBag.Search = search;
            ViewBag.Status = status; // [EKLENDİ]
            ViewBag.Sort = sort;
            ViewBag.TotalCount = _context.Messages.Count(); // [EKLENDİ] Toplam mesaj kartı için
            // [CASE 01] Okunmamış mesaj sayısı
            ViewBag.UnreadCount = _context.Messages.Count(x => !x.IsRead);
            ViewBag.OpenId = open; // [EKLENDİ] ?open=id ile modal açmak için

            return View(query.ToList());
        }

        [HttpGet] // [EKLENDİ] GET/POST eşleşmesi için açık attribute
        public IActionResult CreateMessage()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateMessage(Message message)
        {
            // [CASE 01] Ad, e-posta, konu ve mesaj doğrulaması
            if (!ModelState.IsValid)
                return View(message);

            message.SendDate = DateTime.Now;
            message.IsRead = false;
            _context.Messages.Add(message);
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }

        // [CASE 01] Okundu / okunmadı durumu geçişi
        public IActionResult ToggleRead(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                value.IsRead = !value.IsRead;
                _context.SaveChanges();
            }
            return RedirectToAction("MessageList");
        }

        // [EKLENDİ] Modal içinden mesajı tekrar okunmadı olarak işaretleme
        public IActionResult MarkAsUnread(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                value.IsRead = false;
                _context.SaveChanges();
            }
            return RedirectToAction("MessageList");
        }

        // [CASE 01] Modal açıldığında okundu işaretleme ve güncel sayaç
        [HttpPost]
        [ValidateAntiForgeryToken] // [EKLENDİ] Yeni view'deki RequestVerificationToken başlığı ile eşleşme
        public IActionResult MarkAsRead(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null && !value.IsRead)
            {
                value.IsRead = true;
                _context.SaveChanges();
            }
            return Json(new { unreadCount = _context.Messages.Count(x => !x.IsRead) });
        }

        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                _context.Messages.Remove(value);
                _context.SaveChanges();
            }
            return RedirectToAction("MessageList");
        }
    }
}
