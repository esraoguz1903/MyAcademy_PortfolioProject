using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;

namespace Portfolio.Controllers
{
    public class TechStackController : Controller
    {
        private readonly AppDbContext _context;
        public TechStackController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(TechCategory? category)
        {
            var techstack = _context.TechStacks.AsQueryable();
            if (category.HasValue) //yapısı gereği nullable olmayan türleri ? ile null olabilir diye bildiririz. Bu şekilde ? işaretli tipler için(int? datetime? enum?...) değerin boş olup olmadığının kontrolünü HasValue ile yapıyoruz. Mesela string değer yapısı gereği nullable olabilir o yüzden ona string.IsNullorEmpty ile kontrol ediyoruz.
            {
                techstack = techstack.Where(x => x.Category == category.Value);  //Eğer değişken boş değilse içindeki değeri de Value ile alıyoruz.
            }
            return View(techstack.ToList());
        }

        [HttpGet]
        public IActionResult CreateTechStack()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateTechStack(TechStack techStack)
        {
            _context.TechStacks.Add(techStack);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateTechStack(int id)
        {
            var techStackId = _context.TechStacks.Find(id);
            return View(techStackId);
        }

        [HttpPost]
        public IActionResult UpdateTechStack(TechStack techStack)
        {
            _context.TechStacks.Update(techStack);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteTechStack(int id)
        {
            var techStackId = _context.TechStacks.Find(id);
            _context.TechStacks.Remove(techStackId);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
