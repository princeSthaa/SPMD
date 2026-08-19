using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SPMD.Models;
using SPMD.Services;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SPMD.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;

        public LoginModel(AuthService authService, UserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [BindProperty]
        public LoginDto Input { get; set; } = new();

        public string? ReturnUrl { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet(string? returnUrl = null, string? success = null)
        {
            ReturnUrl = returnUrl;
            SuccessMessage = success;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userService.GetByEmailAsync(Input.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(Input.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt. Please check your credentials.");
                return Page();
            }

            // Auto-activate user so unverified email does not block login
            if (!user.IsActive)
            {
                user.IsActive = true;
                await _userService.UpdateAsync(user);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.Name.ToString()),
                new Claim("TenantId", (user.TenantId > 0 ? user.TenantId : 1).ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // First-login password change check disabled for now as requested
            // if (user.RequiresPasswordChange)
            // {
            //     return RedirectToPage("/Account/SetupCredentials");
            // }

            return LocalRedirect(returnUrl ?? "/Index");
        }
    }
}
