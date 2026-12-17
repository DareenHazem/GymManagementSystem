using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Contract;
using GymManagementSystem.Repositriy.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membership;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membership, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membership = membership;
            _attachmentService = attachmentService;
        }

        private const string PhotosFolder = "MembersPhoto";
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default)
        {
            // must be old enough 16 or more
            bool isOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOld)
                return false;

            //Email and phone must be unique
            if (await _memberRepository.AnyAsync(E => E.Email == model.Email, cancellationToken))
                return false;
            if( await _memberRepository.AnyAsync(P => P.Phone == model.Phone, cancellationToken))
                return false;

            // Photo uploading
            await using var photoInputStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoInputStream, model.PhotoFile.FileName, PhotosFolder, cancellationToken);
            if (string.IsNullOrEmpty(photo))
                return false;


            var Member = _mapper.Map<Entities.Member>(model);
            Member.Photo = photo;
            var result = await _memberRepository.AddAsync(Member, cancellationToken);
            return result>0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default)
        {
            var Members = await _memberRepository.GetAllAsync(cancellationToken);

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

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken cancellationToken = default)
        {
            var Updatemember = await _memberRepository.FirstOrDefaultAsync(i=> i.Id == id);
            return Updatemember is null ?null: _mapper.Map<UpdateMemberViewModel>(Updatemember);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default)
        {
           var member= await _memberRepository.FirstOrDefaultAsync(i=> i.Id == id , true, cancellationToken); //unmodified
            if (member is null)
                return false;

            // Can't update person data if they enter an email or phone that already exists
            if (await _memberRepository.AnyAsync(e => e.Email == model.Email && e.Id != id))
                return false;
            if (await _memberRepository.AnyAsync(p => p.Phone == model.Phone && p.Id != id))
                return false;

            // Map to save the updates and we have to method to map
            // This map is differnet because we need mapping in the same object(Member) not a new one
            // Because we update the obj not creating a new one
            var updated= _mapper.Map(model,member);
            member.UpdatedAt = DateTime.UtcNow;
            var result = await _memberRepository.UpdateAsync(cancellationToken);
            return result > 0;
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken cancellationToken)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, cancellationToken);

            if (member is null)
                return false;
            //Has active or Memberships 
           if(await _membership.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.UtcNow, cancellationToken))
                return false;

            var result = await _memberRepository.DeleteAsync(member, cancellationToken);

            return result > 0;
        }
    }
}
