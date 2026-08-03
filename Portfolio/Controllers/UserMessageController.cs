using Microsoft.AspNetCore.Mvc;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;

namespace Portfolio.Controllers
{
    public class UserMessageController : Controller
    {
        private readonly AppDbContext _context;

        public UserMessageController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult ListMessage(bool? isRead)
        {
            var messageQuery = _context.UserMessages.AsQueryable(); //AsQueryable metodu mesajları vt den çekilebilir olarak hazırlıyor.
            if (isRead.HasValue)
            {
                messageQuery = messageQuery.Where(x => x.IsRead == isRead.Value);
            }
            
            return View(messageQuery.ToList());
        }

        [HttpGet]
        public ActionResult IsRead(int id)
        {
            var okundumu = _context.UserMessages.Find(id);
            if (okundumu != null)
            {
                okundumu.IsRead = true;
            }
            _context.SaveChanges();
            return RedirectToAction("ListMessage");
        }

        public IActionResult DeleteMessage(int id)
        {
            var message = _context.UserMessages.Find(id);
            _context.UserMessages.Remove(message);
            _context.SaveChanges();
            return RedirectToAction("ListMessage");
        }
    }
}
