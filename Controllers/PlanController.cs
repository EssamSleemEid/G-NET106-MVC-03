using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G_NET106_MVC_03.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _context;
        public PlanController(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _context.Plans
                .AsNoTracking()
                .ToListAsync();
            return View(plans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var plan = await _context.Plans
                .Include(p => p.Memberships)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (plan is null)
                return NotFound();
            if (plan.IsActive)
            {
                var hasActiveOrUpcoming = plan.Memberships
                    .Any(m => m.EndDate > DateTime.Now);
                if (hasActiveOrUpcoming)
                {
                    TempData["Error"] = "Cannot deactivate a plan with active or upcoming memberships.";
                    return RedirectToAction(nameof(Index));
                }
            }
            plan.IsActive = !plan.IsActive;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
