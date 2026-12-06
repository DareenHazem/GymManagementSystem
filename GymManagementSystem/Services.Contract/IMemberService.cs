using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken cancellationToken = default);
    }
}
