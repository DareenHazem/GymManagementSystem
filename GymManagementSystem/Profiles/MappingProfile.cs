using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.Extensions.Options;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapper();
            MembershipMapper();
        }

        private void MemberMapper()
        {
            #region Comments
            // AutoMapper maps properties by name automatically using the basic method.
            // However, the Gender property has a different data type so we need extra configuration to specify how to map it.
            // .ForMember(dest => dest.Gender ,options => options.MapFrom(src => src.Gender.ToString()));
            // but as gender is simple property not like address complex proprty, the auto mapper will automatically make the enum gender to string

            #endregion
            
            CreateMap<Member, MemberViewModel>();


            #region Manual Member to MemberDetailsViewModel
            //var MemberModel = new MemberDetailsViewModel
            //{
            //    Name = Member.Name,
            //    Phone = Member.Phone,
            //    Email = Member.Email,
            //    Gender = Member.Gender.ToString(),
            //    DOB = Member.DOB.ToShortDateString(),
            //    Address = $"{Member.Address.BuildingNumber} {Member.Address.Street}, {Member.Address.City}",
            //    MembershipStatus = Member.MemberSubscribitions.FirstOrDefault()?.Status,
            //    MembershipStartDate = Member.MemberSubscribitions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = Member.MemberSubscribitions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    PlanName = Member.MemberSubscribitions.FirstOrDefault()?.Plan.Name
            //}; 
            #endregion

            CreateMap<Member, MemberDetailsViewModel>()
             .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
             .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberSubscribitions.Select(ms => ms.Status).FirstOrDefault()))
             .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberSubscribitions.Any() ? src.MemberSubscribitions.Select(ms => ms.Status).First() : null))
             .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberSubscribitions.Any() ? src.MemberSubscribitions.Select(ms => ms.StartDate).First().ToShortDateString() : null))
             .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberSubscribitions.Any() ? src.MemberSubscribitions.Select(ms => ms.EndDate).First().ToShortDateString() : null))
             .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberSubscribitions.Select(ms => ms.Plan.Name).FirstOrDefault()));


            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber= src.BuildingNumber,
                    City= src.City,
                    Street= src.Street,
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));


            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.City = src.City;
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                });
        }

        private void MembershipMapper()
        {
            CreateMap<Membership, MembershipViewModel>();
            CreateMap <Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
