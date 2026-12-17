namespace GymManagementSystem.ViewModels.MembershipViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; } // For the cancel button to know which membership will be deleted
        public int MemberId { get; set; } // For the photo
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = default!;

        // Computed Property
        public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.UtcNow).TotalDays));
    }
}
