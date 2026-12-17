using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Contract
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken CancellationToken = default);

        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken CancellationToken = default);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken CancellationToken = default);

        Task<int> AddAsync(TEntity Entity, CancellationToken CancellationToken = default);

        Task<int> UpdateAsync(CancellationToken CancellationToken = default);

        Task<int> DeleteAsync(TEntity Entity, CancellationToken CancellationToken = default);
    }
}
