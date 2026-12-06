using GymManagementSystem.Entities;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string Address { get; set; } = default!;
        public string DOB { get; set; } = default!;

        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
