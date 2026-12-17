using GymManagementSystem.Entities;
using System.Collections;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>?expression= default!,CancellationToken cancellationToken = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<int> UpdateAsync(CancellationToken cancellationToken);
    }
}
