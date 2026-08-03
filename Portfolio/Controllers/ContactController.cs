using Microsoft.AspNetCore.Mvc;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;

namespace Portfolio.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var contact = _context.ContactInfos.FirstOrDefault();
            return View(contact);
        }

        [HttpGet]
        public IActionResult CreateContact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateContact(ContactInfo contact)
        {
            _context.ContactInfos.Add(contact);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateContact(int id)
        {
            var contact = _context.ContactInfos.Find(id);
            return View(contact);
        }

        [HttpPost]
        public IActionResult UpdateContact(ContactInfo contact)
        {
            _context.ContactInfos.Update(contact);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteContact(int id)
        {
            var contact = _context.ContactInfos.Find(id);
            _context.ContactInfos.Remove(contact);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
