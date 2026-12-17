using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository;
using GymManagementSystem.Repositriy.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositriy
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Memberships
                .Include(m => m.Member)
                .Include(p => p.Plan)
                .OrderBy(m => m.StartDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Memberships
                .Where(ms => ms.Id == memberId && ms.EndDate > DateTime.UtcNow) //Member exists and active - upcoming status
                .MaxAsync(ms=> (DateTime?)ms.EndDate);
        }
    }
}
