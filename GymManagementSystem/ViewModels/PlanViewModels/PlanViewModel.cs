namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class PlanViewModel
    {
        // We will use with Get Http so we don't need validation

        public int Id { get; set; } 
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; } 
        public int DurationDays { get; set; }

        public bool IsActive { get; set; }


    }
}
