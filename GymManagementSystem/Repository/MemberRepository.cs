using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repository
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) 
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken cancellationToken)
        {
            var Members=  await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken);
            return Members;
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken cancellationToken)
        {
            //Complex operation
            var Member = await _dbContext.Members.AsNoTracking()
                .Include(m=> m.MemberSubscribitions.Where(Ms=> Ms.EndDate> now).OrderBy(Ms=> Ms.StartDate).Take(1))
                .ThenInclude(ms=> ms.Plan) //Member -> MemberSubscriptions -> Plan
                .FirstOrDefaultAsync(m=> m.Id == id, cancellationToken); 

            return Member;
        }
    }
}
