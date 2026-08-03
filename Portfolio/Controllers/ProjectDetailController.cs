using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data.Context;


namespace Portfolio.Controllers
{
    [AllowAnonymous]
    public class ProjectDetailController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectDetailController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int id)
        {
            var project = _context.Projects
                                   .Include(x=>x.ProjectImages)
                                   .Include(x=>x.ProjectTechStacks)
                                   .ThenInclude(x=>x.TechStack)
                                   .FirstOrDefault(x => x.Id == id);
            return View(project);
        }
    }
}
