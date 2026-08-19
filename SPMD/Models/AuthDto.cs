namespace SPMD.Models
{
    using System.ComponentModel.DataAnnotations;

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterDto
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@(gmail\.com|hotmail\.com)$", ErrorMessage = "Only @gmail.com and @hotmail.com email addresses are allowed.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).{8,20}$", ErrorMessage = "Password must be 8-20 characters long, contain at least one uppercase letter, and one special character.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public int RoleId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public string? HospitalEmployeeNumber { get; set; }
        
        [RegularExpression(@"^SPMD-\d{3}$", ErrorMessage = "Health ID must be in the format SPMD-123")]
        public string? HealthId { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateTime BirthDate { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
