using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.ViewModels.MembershipViewModels;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositriy.Contract
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken cancellationToken = default);
        Task<DateTime?> GetLatestMembershipEndDate(int memberId,CancellationToken cancellationToken = default);

    }
}
