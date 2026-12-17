using GymManagementSystem.Data;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class GenericRepository<Entity> : IGenericRepository<Entity> where Entity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<Entity> _Set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _Set = _dbContext.Set<Entity>();
        }

        public async Task<IEnumerable<Entity>> GetAllAsync(CancellationToken CancellationToken = default)
        {
           return await _dbContext.Set<Entity>().AsNoTracking().ToListAsync(CancellationToken);
        }
        public async Task<int> AddAsync(Entity Entity, CancellationToken CancellationToken = default)
        {
           _Set.Add(Entity);
           return await SaveAllAsync(CancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<Entity, bool>> predicate, CancellationToken CancellationToken = default)
        {
            return await _Set.AnyAsync(predicate, CancellationToken);
        }

        public async Task<int> DeleteAsync(Entity Entity, CancellationToken CancellationToken = default)
        {
            _Set.Remove(Entity);
            return await SaveAllAsync(CancellationToken);
        }

        public async Task<Entity?> FirstOrDefaultAsync(Expression<Func<Entity, bool>> predicate, bool tracking = false, CancellationToken CancellationToken = default)
        {
            return await(tracking ? _Set.FirstOrDefaultAsync(predicate, CancellationToken) : _Set.AsNoTracking().FirstOrDefaultAsync(predicate, CancellationToken));
        }

        public async Task<int> UpdateAsync(CancellationToken CancellationToken = default)
        {
            return await SaveAllAsync(CancellationToken);
        }

        private async Task<int> SaveAllAsync(CancellationToken CancellationToken)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(CancellationToken);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
