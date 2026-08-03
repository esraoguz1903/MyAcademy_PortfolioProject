using Microsoft.AspNetCore.Mvc;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;
using System.Reflection;

namespace Portfolio.Controllers
{
    public class ProjectController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var projects = _context.Projects.ToList();
            return View(projects);
        }

        [HttpGet]
        public IActionResult CreateProject()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateProject(Project project, IFormFile file)
        {
            ModelState.Remove("ImageUrl");
            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName); //Resmin uzantısını aldık.
                var newImageName = Guid.NewGuid().ToString() + extension; //Resimler üst üste binmesin diye şifreli bir isim oluşturduk.
                var saveLocation = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", newImageName); //Resmin kaydedileceği tam bilgisayar yolunu belirledik.
                using (var stream = new FileStream(saveLocation, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                project.ImageUrl = "/images/" + newImageName;
            }
            if (!ModelState.IsValid)
            {
                return View(project);
            }
            _context.Projects.Add(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateProject(int id)
        {
            var project = _context.Projects.Find(id);
            if(project == null)
            {
                return NotFound();
            }
            return View(project);
        }

        [HttpPost]
        public IActionResult UpdateProject(Project project, IFormFile file)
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
                project.ImageUrl = "/images/" + newImageName;
            }
            // EĞER yeni resim seçilmediyse, about.ImageUrl değeri View'daki hidden input'tan gelen ESKİ resim yolu olarak kalır.

            if (!ModelState.IsValid)
            {
                return View(project);
            }
            _context.Projects.Update(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteProject(int id)
        {
            var project = _context.Projects.Find(id);
            _context.Projects.Remove(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
