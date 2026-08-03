using Microsoft.AspNetCore.Mvc;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;
using System.IO;

namespace Portfolio.Controllers
{
    public class BannerController : Controller
    {
        private readonly AppDbContext _context;

        public BannerController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var bannerInfo = _context.Banners.FirstOrDefault();
            return View(bannerInfo);
        }

        [HttpGet]
        public IActionResult CreateBanner()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBanner(Banner banner, IFormFile file)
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
                banner.ImageUrl = "/images/" + newImageName;
            }
            _context.Banners.Add(banner);
            _context.SaveChanges();
            return RedirectToAction("Index");
        } 

        [HttpGet]
        public IActionResult UpdateBanner(int id)
        {
            var banner = _context.Banners.Find(id);
            if (banner == null)
            {
                return NotFound();
            }
            return View(banner);
        }

        [HttpPost]
        public IActionResult UpdateBanner(Banner banner, IFormFile file)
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
                banner.ImageUrl = "/images/" + newImageName;
            }
            // EĞER yeni resim seçilmediyse, about.ImageUrl değeri View'daki hidden input'tan gelen ESKİ resim yolu olarak kalır.

            if (!ModelState.IsValid)
            {
                return View(banner);
            }
            _context.Banners.Update(banner);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteBanner(int id)
        {
            var banner = _context.Banners.Find(id);
            _context.Banners.Remove(banner);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
