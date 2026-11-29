using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositriy.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositriy
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellationToken)
        {
            return await _dbContext.Memberships.AnyAsync(predicate , cancellationToken);
        }
    }
}
