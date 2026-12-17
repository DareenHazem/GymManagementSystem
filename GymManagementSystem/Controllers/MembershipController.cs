using GymManagementSystem.Repositriy.Contract;
using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var membershipsViewModel = await _membershipService.GetAllMembershipAsync(cancellationToken);
            return View(membershipsViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int?memberId, CancellationToken cancellationToken)
        {
            await PopulateDropDownsAsync(cancellationToken);

            // We made it takes the Viewmodel because 
            return View(new CreateMembershipViewModel()
            {
                MemberId = memberId ?? 0, //If we opened the view 0 = <option value="0">Choose a member</option>
                StartDate = DateTime.UtcNow
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(cancellationToken);
                return View(model);
            }
            var result = await _membershipService.CreateMembershipAsync(model, cancellationToken);

            if (!result)
            {
                ModelState.AddModelError("", "Membership Cannot be created");
                await PopulateDropDownsAsync(cancellationToken);
                return View(model);

            }

            TempData[key: "SuccessMessage"] = "Membership Created Succesfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = "Membership failed to cancel or delete";
            else
                TempData["SuccessMessage"] = "Membership succesfully canclled";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropDownsAsync(CancellationToken cancellationToken)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetAllPlansForDropDownAsync(cancellationToken), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetAllMembersForDropDownAsync(cancellationToken), "Id", "Name");
        }
    }

}
