using GymManagementSystem.Entities;
using System.Collections;

namespace GymManagementSystem.Repository.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<int> UpdateAsync(CancellationToken cancellationToken);
    }
}
