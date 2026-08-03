using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;

namespace Portfolio.Controllers
{
    public class AboutController : Controller
    {

        private readonly AppDbContext _context;

        public AboutController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var about = _context.Abouts.FirstOrDefault();
            return View(about);
        }

        [HttpGet]
        public IActionResult CreateAbout()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateAbout(About about, IFormFile file)
        {
            if(file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName); //Resmin uzantısını aldık.
                var newImageName = Guid.NewGuid().ToString() + extension; //Resimler üst üste binmesin diye şifreli bir isim oluşturduk.
                var saveLocation = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", newImageName); //Resmin kaydedileceği tam bilgisayar yolunu belirledik.
                using (var stream = new FileStream(saveLocation, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                about.ImageUrl = "/images/" + newImageName;
            }
            _context.Abouts.Add(about);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateAbout(int id)
        {
            var about = _context.Abouts.Find(id);
            if (about == null)
            {
                return NotFound();
            }
            return View(about);
        }

        [HttpPost]
        public IActionResult UpdateAbout(About about, IFormFile file)
        {
            ModelState.Remove("ImageUrl");

            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName);
                var newImageName = Guid.NewGuid().ToString() + extension;
                var saveLocation = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", newImageName);

                using (var stream = new FileStream(saveLocation, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // Yeni resim seçildiyse yeni yolu ata
                about.ImageUrl = "/images/" + newImageName;
            }
            // EĞER yeni resim seçilmediyse, about.ImageUrl değeri View'daki hidden input'tan gelen ESKİ resim yolu olarak kalır.

            if (!ModelState.IsValid)
            {
                return View(about);
            }

            _context.Abouts.Update(about);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteAbout(int id)
        {
            var about = _context.Abouts.Find(id);
            _context.Abouts.Remove(about);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
