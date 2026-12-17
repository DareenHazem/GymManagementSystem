using GymManagementSystem.Entities.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {

        [Required(ErrorMessage = "Profile Photo is required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; } = default!;

        [Required(ErrorMessage ="Name is required")]
        [StringLength(50, MinimumLength =2 , ErrorMessage ="Name must be between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage="Name must be letters and spaces only")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email at max is 100 chars")]
        [EmailAddress(ErrorMessage ="Wrong Email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name= "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number is required")]
        [Range(1,9000,ErrorMessage = "Building Number Must be in valid Range[1-9000]")]
        [Display(Name="BuildingNo.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Street should be between 3 and 50")]
        [RegularExpression(@"^[a-zA-Z]+$")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "City should be between 3 and 50")]
        [RegularExpression(@"^[a-zA-Z]+$")]
        public string City { get; set; } = default!;

    }
}
