using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.Repositriy;
using GymManagementSystem.Repositriy.Contract;
using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
           _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var message = TempData["SuccessMessage"];
            Console.WriteLine($"Success Message: {message}");

            var plansViewModel = await _planService.GetAllPlansAsync(cancellationToken);
            return View(plansViewModel); 
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var updatePlanViewModel = await _planService.GetPlantoUpdateAsync(id, cancellationToken);
            if(updatePlanViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(updatePlanViewModel);
        }

        [ValidateAntiForgeryToken] //Action filter
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel UpdatedPlan, CancellationToken cancellationToken)
        {
            if(!ModelState.IsValid) 
            {
                return View(UpdatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, cancellationToken);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Succesfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("", "Plan can't be updated successfully");
                return View(UpdatedPlan);
            }

        }

        [ValidateAntiForgeryToken] //Action filter
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
           var result= await _planService.ToggleActivitionAsync(id, cancellationToken);
           if (result)
                TempData["SuccessMessage"] = "Plan Activity Changed";
           else
                TempData["ErrorMessage"] = "Failed to change activity of plan";

           return RedirectToAction(nameof(Index));
        }

        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
