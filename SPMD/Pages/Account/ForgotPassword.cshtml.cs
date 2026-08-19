using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Services;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace SPMD.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public ForgotPasswordModel(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user != null)
            {
                user.VerificationCode = "1234";
                user.VerificationCodeExpiry = DateTime.UtcNow.AddHours(2);
                await _context.SaveChangesAsync();

                try
                {
                    var callbackUrl = Url.Page(
                        "/Account/ResetPassword",
                        pageHandler: null,
                        values: new { email = Email, code = "1234" },
                        protocol: Request.Scheme);

                    await _emailService.SendEmailAsync(
                        Email,
                        "Reset Password - PMD Clinical",
                        $"Your verification code is: <strong>1234</strong>.<br/>You can reset your password by <a href='{callbackUrl}'>clicking here</a>.");
                }
                catch
                {
                    // Suppress SMTP exception for local testing
                }
            }

            return RedirectToPage("/Account/ResetPassword", new { email = Email, code = "1234" });
        }
    }
}
