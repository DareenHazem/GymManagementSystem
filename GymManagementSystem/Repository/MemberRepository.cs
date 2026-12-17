using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository //(The member interface for the specfic func)
    {
        public MemberRepository(GymDbContext dbContext): base(dbContext)
        { }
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
