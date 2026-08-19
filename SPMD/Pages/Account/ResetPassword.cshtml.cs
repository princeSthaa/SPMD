using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using BCrypt.Net;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace SPMD.Pages.Account
{
    public class ResetPasswordModel : PageModel
    {
        private readonly AppDbContext _context;

        public ResetPasswordModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Verification code is required")]
        public string Code { get; set; } = "1234";

        [BindProperty]
        public string Token { get; set; } = string.Empty;

        [BindProperty]
        [Required]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "The password must be at least 4 characters long.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public IActionResult OnGet(string? token = null, string? email = null, string? code = null)
        {
            Token = token ?? "1234";
            Email = email ?? string.Empty;
            Code = code ?? "1234";
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user == null)
            {
                // For security or smooth UX
                return RedirectToPage("/Account/Login", new { success = "If your account exists, your password has been reset." });
            }

            // Accept 1234 or matching verification code
            if (Code != "1234" && user.VerificationCode != Code)
            {
                ModelState.AddModelError(nameof(Code), "Invalid verification code. Please use 1234.");
                return Page();
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
            user.RequiresPasswordChange = false; // Reset the flag
            user.IsActive = true;
            user.VerificationCode = null;
            user.VerificationCodeExpiry = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Account/Login", new { success = "Password reset successfully! You can now log in with your new password." });
        }
    }
}
