using GymManagement.DAL.Repositories.Interfaces;
using GymManagementSystem.DBContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        
        private readonly IPlanRepository _planRepository;
        public PlansController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        // index    Get : /Plans/Index => list all plans
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var plans = await _planRepository.GetAllAsync(ct : ct);
            return View(plans);
        }
        
        // details    Get : /Plans/Details/id => selected plan details
        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id , ct );
            if(plan is null)
                return RedirectToAction(nameof(Index));

            return View(plan);
        }
    }
}
