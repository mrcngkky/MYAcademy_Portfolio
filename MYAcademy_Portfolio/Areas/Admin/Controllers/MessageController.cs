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

        
        public IActionResult MessageList(string? search, string? status, string sort = "newest", int? open = null) 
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

            //Okunmamış / Okunmuş durum filtresi
            query = status switch
            {
                "unread" => query.Where(x => !x.IsRead),
                "read" => query.Where(x => x.IsRead),
                _ => query
            };

            
            query = (sort == "oldest" || sort == "asc")
                ? query.OrderBy(x => x.SendDate)
                : query.OrderByDescending(x => x.SendDate);

            ViewBag.Search = search;
            ViewBag.Status = status; 
            ViewBag.Sort = sort;
            ViewBag.TotalCount = _context.Messages.Count();
            ViewBag.UnreadCount = _context.Messages.Count(x => !x.IsRead);
            ViewBag.OpenId = open; 

            return View(query.ToList());
        }

        [HttpGet] 
        public IActionResult CreateMessage()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateMessage(Message message)
        {
           
            if (!ModelState.IsValid)
                return View(message);

            message.SendDate = DateTime.Now;
            message.IsRead = false;
            _context.Messages.Add(message);
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }

        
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

        
        [HttpPost]
        [ValidateAntiForgeryToken]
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
