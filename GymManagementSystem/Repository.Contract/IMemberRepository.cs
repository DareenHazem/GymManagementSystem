using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Contract
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken cancellationToken = default);
       
    }
}
