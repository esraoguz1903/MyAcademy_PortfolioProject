using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data.Context;

namespace Portfolio.ViewComponents.Default_Index
{
    public class _DefaultSelectedWorkViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultSelectedWorkViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var selectedWork = _context.Projects.Include(x=> x.ProjectImages)
                                                .Include(x=>x.ProjectTechStacks)
                                                .ThenInclude(x=>x.TechStack)
                                                .OrderByDescending(z=>z.Id)
                                                .Take(3)
                                                .ToList();
            return View(selectedWork);
        }
    }
}
