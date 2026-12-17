using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.Repositriy;
using GymManagementSystem.Repositriy.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper, IMemberRepository memberRepository, IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken cancellationToken = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithPlanAndMemberAsync(cancellationToken);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken cancellationTokent = default)
        {
            var members = await _memberRepository.GetAllAsync(cancellationTokent);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken cancellationToken = default)
        {
            var Activeplans = await _planRepository.GetAllAsync(p=> p.IsActive == true, cancellationToken);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(Activeplans);

        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken cancellationToken = default)
        {
            //check Member Exist
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId))
                return false;
            //Check Plan exist -active
            // we will not do the same way we did with member with plan because we need to store it for the end date
            var plan = await _planRepository.GetByIdAsync(model.PlanId, cancellationToken);
            if (plan is null || !plan.IsActive)
                return false;
            
            //check start Date
            if(model.StartDate.Date < DateTime.Today) 
                return false;

            //Check Latest end Date"=> Queue Subscription Pattern
            var LatestEndDate = await _membershipRepository.GetLatestMembershipEndDate(model.MemberId,cancellationToken);
            if(LatestEndDate.HasValue && model.StartDate < LatestEndDate)
            {
                 model.StartDate = LatestEndDate.Value; 
            }

            //Create Membership : AddAsync
            //It's better to use manaul mapping when adding a complex element in M-M table
            var CreateMembership = new Membership()
            {
                StartDate = model.StartDate,
                PlanId = model.PlanId,
                MemberId = model.MemberId,
                EndDate= model.StartDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(CreateMembership, cancellationToken) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken cancellationToken = default)
        {
           var membership = await _membershipRepository.FirstOrDefaultAsync(m=> m.Id == id && m.EndDate > DateTime.UtcNow,true,cancellationToken); // active & upcoming
           if (membership is null)
                return false;

           //Upcoming only
           if(membership.StartDate > DateTime.UtcNow)
            {
               return await _membershipRepository.DeleteAsync(membership)>0;
            }
           //Active
            else
            {
                membership.EndDate = DateTime.UtcNow;
                membership.UpdatedAt = DateTime.UtcNow;
                return await _membershipRepository.UpdateAsync(cancellationToken) > 0;

            }
        }
    }
}
