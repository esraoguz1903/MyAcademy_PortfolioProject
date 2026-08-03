using Microsoft.AspNetCore.Mvc;
using Portfolio.Data.Context;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalProjectCount = _context.Projects.Count(),
                TotalMessages = _context.UserMessages.Count(),
                UnreadMessageCount = _context.UserMessages.Count(x => x.IsRead == false),
                LastMessages = _context.UserMessages.OrderByDescending(x=>x.Id).Take(5).ToList(),
                TotalTechStack = _context.TechStacks.Count(),
                LastProjects = _context.Projects.OrderByDescending(x=>x.Id).Take(3).ToList()
            };
            return View(model);
        }
    }
}
