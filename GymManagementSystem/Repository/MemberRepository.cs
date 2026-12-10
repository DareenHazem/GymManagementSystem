using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, cancellationToken);
        }

        public async Task<int> AddAsync(Member model, CancellationToken cancellationToken = default)
        {
            await _dbContext.AddAsync(model, cancellationToken);
            return await SaveAllAsync();
        }
        public async Task<int> UpdateMemberAsync(CancellationToken cancellationToken = default)
        {
            return await SaveAllAsync();
        }  
        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken cancellationToken = default)
        {
            return await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, cancellationToken) : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, cancellationToken));
        }
       
        private async Task<int> SaveAllAsync()
        {
            try
            {
                return await _dbContext.SaveChangesAsync();

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Member model, CancellationToken cancellationToken = default)
        {
            _dbContext.Members.Remove(model);
           return await SaveAllAsync();
        }
    }
}
