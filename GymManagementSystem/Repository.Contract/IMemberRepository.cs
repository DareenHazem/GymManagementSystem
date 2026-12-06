using GymManagementSystem.Entities;

namespace GymManagementSystem.Repository.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken cancellationToken= default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken cancellationToken = default);
    }
}
