using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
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

        #region index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        } 
        #endregion

        #region Details
        public async Task<IActionResult> Details([FromRoute] int Id, CancellationToken cancellationToken)
        {
            var Member = await _memberService.GetMemberDetailsAsync(Id, cancellationToken);

            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member doesn't exist";

                return RedirectToAction(nameof(Index));
            }

            return View(Member);
        } 
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, cancellationToken);
            if (!result)
            {
                ModelState.AddModelError("", "Cannot Create Member");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));

        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
        {
            var UpdateMember = await _memberService.GetMemberToUpdate(id, cancellationToken);
            if (UpdateMember == null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(UpdateMember);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError("","Member Cannot be edited");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Edited Succesfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            var MemberDetails = await _memberService.GetMemberDetailsAsync(id, cancellationToken);
            if(MemberDetails is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(MemberDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (!result)
                TempData[key: "ErrorMessage"] = "Failed to Delete Member";
            else
                TempData[key: "SuccessMessage"] = "Succesfully Deleted Member";

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
