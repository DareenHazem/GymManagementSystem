using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Contract
{
    public interface IMembershipService
    {
        //We didn't inherit from the Generic Interface because the `GetAllAsync` here doesn't return only the Memberships.
        //It also retrieves the related Plans and Members' names, so it requires a specific implementation.
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken cancellationToken = default);

        // These 2 ViewModels (Plan-MemberSelectList) because we only want Id & name not the other attribuites like price 
        // and we didn't have 2 ViewModels that has only these 2 attribuites (id-name) so we made them
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ccancellationTokent = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken cancellationToken = default);
        Task<bool> CancelMembershipAsync(int id, CancellationToken cancellationToken = default);

    }
}
