using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace GymManagementSystem.Repository
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(cancellationToken);
            return plans;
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
