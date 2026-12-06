using AutoMapper;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default)
        {
            var Members = await _memberRepository.GetAllMemberAsync(cancellationToken);

            //return Members.Select(M => new MemberViewModel
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Gender = M.Gender.ToString(),
            //    Phone = M.Phone,
            //    Email = M.Email
            //});

            return _mapper.Map<IEnumerable<MemberViewModel>>(Members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var Member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, now, cancellationToken);

            if(Member == null) 
                return null;

            return _mapper.Map<MemberDetailsViewModel>(Member);
        }
    }
}
