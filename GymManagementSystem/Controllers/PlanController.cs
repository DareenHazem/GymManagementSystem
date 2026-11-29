using GymManagementSystem.Data;
using GymManagementSystem.Repositriy;
using GymManagementSystem.Repository.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Repositriy.Contract;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            //var plans = await dbcontext.Plans.ToListAsync(); // Select * From table plans
            var plans = await _planRepository.GetAllAsync(cancellationToken);
            return View(plans); // From controller to view
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            //Plan is null => No edit
            //Plan isInActive =>No Edit
            //Plan has active Memberships => No edit

            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can't be updated, Because either is not active or not found";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This plan can't be edited, Because it has active members";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }


        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
