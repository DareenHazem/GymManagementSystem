using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositriy.Contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellationToken);
    }
}
