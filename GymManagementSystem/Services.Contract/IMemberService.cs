using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model , CancellationToken cancellationToken = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken cancellationToken = default);

        Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel model , CancellationToken cancellationToken = default);
        Task<bool> RemoveMemberAsync(int id, CancellationToken cancellationToken);
    }
}
