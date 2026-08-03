using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data.Context;
using Portfolio.Data.Entities;
using System.Reflection;

namespace Portfolio.Controllers
{
    public class ProjectGalleryController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectGalleryController(AppDbContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            return View();
        }

        //id ye göre proje detay görseli listeleme
       
        public IActionResult ListImage(int id)
        {
            var images = _context.ProjectImages.Where(x=>x.ProjectId == id).ToList();
            return View(images);
        }

        [HttpGet]
        public IActionResult AddImage()
        {
            var projects = _context.Projects.ToList();
            ViewBag.prj = new SelectList(projects, "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult AddImage(ProjectImage projectImage, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName); //Resmin uzantısını aldık.
                var newImageName = Guid.NewGuid().ToString() + extension; //Resimler üst üste binmesin diye şifreli bir isim oluşturduk.
                var saveLocation = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", newImageName); //Resmin kaydedileceği tam bilgisayar yolunu belirledik.
                using (var stream = new FileStream(saveLocation, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                projectImage.ImageUrl = "/images/" + newImageName;
            }
            _context.ProjectImages.Add(projectImage);
            _context.SaveChanges();
            return RedirectToAction("ListImage", new {id = projectImage.ProjectId});
        }

        public IActionResult DeleteImage(int id)
        {
            var image = _context.ProjectImages.Find(id);
            var whichProject = image.ProjectId;
            _context.ProjectImages.Remove(image);
            _context.SaveChanges();
            return RedirectToAction("ListImage", new { id = whichProject });
        }
        

        
    }
}
