using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken cancellationToken= default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Expression<Func<Member,bool>> predicate,CancellationToken cancellationToken= default);

        Task<int> AddAsync(Member model , CancellationToken cancellationToken= default);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate,bool tracking = false ,CancellationToken cancellationToken = default);

        Task<int> UpdateMemberAsync(CancellationToken cancellationToken = default);

        Task<int> DeleteAsync(Member model,CancellationToken cancellationToken = default);
    }
}
