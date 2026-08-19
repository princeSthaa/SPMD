using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using SPMD.Services;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SPMD.Pages.Admin
{
    [Authorize(Roles = "SuperAdmin,Admin,Pharmacist")]
    public class UsersModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly AuthService _authService;

        public UsersModel(AppDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public List<User> Users { get; set; } = new();

        [BindProperty]
        public RegisterDto NewUser { get; set; } = new();

        public async Task OnGetAsync()
        {
            Users = await _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.Email)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(int userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId == userId.ToString())
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToPage();
            }

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user != null)
            {
                if (user.Role.Name == RoleName.SuperAdmin)
                {
                    TempData["ErrorMessage"] = "Super Admin account cannot be deleted.";
                    return RedirectToPage();
                }

                try
                {
                    // If the user has a doctor profile, remove it too
                    var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
                    if (doctor != null) _context.Doctors.Remove(doctor);

                    var pharmacist = await _context.Pharmacists.FirstOrDefaultAsync(ph => ph.UserId == userId);
                    if (pharmacist != null) _context.Pharmacists.Remove(pharmacist);

                    var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
                    if (patient != null) _context.Patients.Remove(patient);

                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"User {user.Email} deleted successfully.";
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] = $"Cannot delete {user.Email} because this account has associated clinical records (Prescriptions, Audit Logs, etc.). Try deactivating the account instead.";
                }
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleStatusAsync(int userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId == userId.ToString())
            {
                TempData["ErrorMessage"] = "You cannot deactivate your own account.";
                return RedirectToPage();
            }

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user != null)
            {
                if (user.Role.Name == RoleName.SuperAdmin && user.IsActive)
                {
                    TempData["ErrorMessage"] = "Super Admin account cannot be deactivated.";
                    return RedirectToPage();
                }

                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"User {user.Email} {(user.IsActive ? "activated" : "deactivated")} successfully.";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreateUserAsync()
        {
            if (!User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                Users = await _context.Users
                    .Include(u => u.Role)
                    .OrderBy(u => u.Email)
                    .ToListAsync();
                return Page();
            }

            var targetRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == NewUser.RoleId);
            if (targetRole == null || targetRole.Name == RoleName.Patient || targetRole.Name == RoleName.SuperAdmin)
            {
                ModelState.AddModelError(string.Empty, "Invalid role selected. Admins can only create Doctor, Pharmacist, or Admin accounts.");
                Users = await _context.Users
                    .Include(u => u.Role)
                    .OrderBy(u => u.Email)
                    .ToListAsync();
                return Page();
            }

            var user = await _authService.RegisterAsync(NewUser);
            if (user != null)
            {
                user.IsActive = true; // Auto-activate Admin-created accounts
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Staff account for {user.Email} created successfully.";
                return RedirectToPage();
            }

            ModelState.AddModelError(string.Empty, "User creation failed. Email might already exist.");
            Users = await _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.Email)
                .ToListAsync();
            return Page();
        }
    }
}