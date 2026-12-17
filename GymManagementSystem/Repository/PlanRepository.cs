using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? expression, CancellationToken cancellationToken)
        {
            IQueryable<Plan> query = _dbContext.Plans.AsNoTracking();
            if (expression is null)
            {
                query = query.Where(expression);
            }
            return await query.ToListAsync(cancellationToken);
        }
        public async Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken);
        }

        public async Task<int> UpdateAsync(CancellationToken cancellationToken)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
