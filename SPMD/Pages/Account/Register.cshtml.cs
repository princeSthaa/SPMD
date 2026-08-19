using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SPMD.Models;
using SPMD.Services;
using System.Threading.Tasks;

namespace SPMD.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AuthService _authService;

        public RegisterModel(AuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public RegisterDto Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _authService.RegisterAsync(Input);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Registration failed. An account with this email may already exist or the role is invalid.");
                return Page();
            }

            return RedirectToPage("./Login", new { success = "Account created successfully! You can now log in." });
        }
    }
}
