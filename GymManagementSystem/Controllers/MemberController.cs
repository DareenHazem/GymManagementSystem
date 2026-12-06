using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details([FromRoute] int Id , CancellationToken cancellationToken)
        {
            var Member = await _memberService.GetMemberDetailsAsync(Id, cancellationToken);

            if (Member is null) {
                TempData["ErrorMessage"] = "Member doesn't exist";

                return RedirectToAction(nameof(Index));
            }

            return View(Member);
        }
    }
}
