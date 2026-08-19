using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using SPMD.Services;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SPMD.Pages.Dispensing
{
    [Authorize(Roles = "Pharmacist,Admin,Doctor")]
    public class ProcessModel : PageModel

    {
        private readonly AppDbContext _context;
        private readonly DispensingService _dispensingService;

        public ProcessModel(AppDbContext context, DispensingService dispensingService)
        {
            _context = context;
            _dispensingService = dispensingService;
        }

        public Prescription? Prescription { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Prescription = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                .ThenInclude(pi => pi.Medicine)
                .ThenInclude(m => m.Batches)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (Prescription == null || Prescription.Status != PrescriptionStatus.Issued)
            {
                return RedirectToPage("./Queue");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                .ThenInclude(pi => pi.Medicine)
                .ThenInclude(m => m.Batches)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (prescription == null) return NotFound();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Challenge();
            int userId = int.Parse(userIdClaim);

            var pharmacist = await _context.Pharmacists.FirstOrDefaultAsync(ph => ph.UserId == userId);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
            
            int? pharmId = pharmacist?.PharmacistId;
            int? docId = doctor?.DoctorId;

            if (pharmId == null && docId == null && !User.IsInRole("SuperAdmin"))
            {
                ModelState.AddModelError(string.Empty, "No authorized clinical profile found for your account. Dispensing requires a Pharmacist or Doctor profile.");
                Prescription = prescription;
                return Page();
            }

            var role = User.IsInRole("Doctor") ? "Doctor" : "Pharmacist";

            try
            {
                foreach (var item in prescription.Items)
                {
                    bool success = await _dispensingService.DispenseMedicationAsync(
                        item.PrescriptionItemId, 
                        pharmId,
                        docId,
                        userId,
                        (double)item.Quantity, 
                        userIdClaim,
                        role
                    );

                    if (!success)
                    {
                        ModelState.AddModelError(string.Empty, $"Failed to dispense {item.Medicine?.MedicineName ?? "Unknown Medication"}. Please check stock availability.");
                        Prescription = prescription;
                        return Page();
                    }
                }

                return RedirectToPage("./Queue", new { success = true, message = "Prescription dispensed successfully." });
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error during dispensing: {ex.Message}");
                Prescription = prescription;
                return Page();
            }
        }
    }
}
