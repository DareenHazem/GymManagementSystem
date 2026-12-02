using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default);

        Task<UpdatePlanViewModel?> GetPlantoUpdateAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> UpdatePlanAsync(int  id,UpdatePlanViewModel UpdatedPlan, CancellationToken cancellationToken = default);

        Task<bool> ToggleActivitionAsync(int id, CancellationToken cancellationToken = default);
    }
}
