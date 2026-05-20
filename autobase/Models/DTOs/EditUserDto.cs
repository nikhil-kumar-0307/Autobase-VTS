using System.ComponentModel.DataAnnotations;

namespace autobase.Models.DTOs
{
    public class EditUserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Employee number is required.")]
        public string EmployeeNumber { get; set; }

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a valid 10-digit number.")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; }

        [Required(ErrorMessage = "Please select a role.")]
        public string Role { get; set; }

        // Leave blank to keep existing password
        [MinLength(4, ErrorMessage = "Password must be at least 4 characters.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        public bool IsActive { get; set; }
    }
}