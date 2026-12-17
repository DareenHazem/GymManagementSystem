using GymManagementSystem.Repository;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.Repositriy.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services
{
    public class PlanServices : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanServices(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken)
        {
            //var plans = await dbcontext.Plans.ToListAsync(); // Select * From table plans
            var plans = await _planRepository.GetAllAsync(cancellationToken: cancellationToken);
            foreach (var p in plans)
            {
                Console.WriteLine($"{p.Name} - {p.IsActive}");
            }
            var plansViewModel = plans.Select(P => new PlanViewModel() //Manual Mapping (Model to ViewMode)
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlantoUpdateAsync(int id, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            //Plan is null => No edit
            //Plan isInActive =>No Edit
            //Plan has active Memberships => No edit

            if (plan == null || !plan.IsActive)
                return null;

            if (await HasCurrentActiveMembershipsAsync(id, cancellationToken))
                return null;

            var updatePlanViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays                

            };

            return updatePlanViewModel;
        }

        public async Task<bool> ToggleActivitionAsync(int id, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            if (plan == null || (plan.IsActive && await HasCurrentActiveMembershipsAsync(id, cancellationToken)))
                return false;

            plan.IsActive= !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(cancellationToken) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            if (plan == null || !plan.IsActive)
                    return false;

            if (await HasCurrentActiveMembershipsAsync(id, cancellationToken))
                return false;

            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(cancellationToken) > 0;

            return result;
        }


        private async Task<bool> HasCurrentActiveMembershipsAsync(int id, CancellationToken cancellationToken)
        {
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
            return hasActiveMemberships;
        }
    }
}
