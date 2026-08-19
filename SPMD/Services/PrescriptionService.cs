using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Data.Repositories;
using SPMD.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.SignalR;
using SPMD.Hubs;

namespace SPMD.Services
{
    public class PrescriptionService : BaseService<Prescription>
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public PrescriptionService(IRepository<Prescription> repository, AppDbContext context, IHubContext<NotificationHub> hubContext) : base(repository)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<ValidationResult> ValidatePrescriptionAsync(Prescription prescription)
        {
            var result = new ValidationResult();

            // 1. Fetch Patient with Allergies and Active Prescriptions
            var patient = await _context.Patients
                .Include(p => p.AllergyRecords)
                .ThenInclude(a => a.Medicine)
                .Include(p => p.Prescriptions)
                .ThenInclude(pr => pr.Items)
                .ThenInclude(pi => pi.Medicine)
                .FirstOrDefaultAsync(p => p.PatientId == prescription.PatientId);

            if (patient == null)
            {
                result.Errors.Add("Patient not found.");
                result.IsValid = false;
                return result;
            }

            // 2. Pre-fetch all Medicines involved in this prescription to avoid N+1
            var medicineIds = prescription.Items.Select(i => i.MedicineId).Distinct().ToList();
            var medicinesMap = await _context.Medicines
                .Include(m => m.GenericName)
                .Where(m => medicineIds.Contains(m.MedicineId))
                .ToDictionaryAsync(m => m.MedicineId);

            // 3. Allergy Check
            foreach (var item in prescription.Items)
            {
                if (!medicinesMap.TryGetValue(item.MedicineId, out var medicine)) continue;

                var matchingAllergy = patient.AllergyRecords.FirstOrDefault(a => 
                    (a.MedicineId == medicine.MedicineId) || 
                    (!string.IsNullOrEmpty(a.Substance) && medicine.MedicineName.Contains(a.Substance, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(a.Substance) && medicine.GenericName != null && medicine.GenericName.Name.Contains(a.Substance, StringComparison.OrdinalIgnoreCase))
                );

                if (matchingAllergy != null)
                {
                    string message = $"Allergy Warning: Patient is allergic to {medicine.MedicineName} (Substance: {matchingAllergy.Substance}). Severity: {matchingAllergy.Severity}.";
                    if (matchingAllergy.Severity == SeverityLevel.Severe)
                    {
                        result.Errors.Add(message);
                        result.IsValid = false;
                    }
                    else
                    {
                        result.Warnings.Add(message);
                        result.RequiresOverride = true;
                    }
                }
            }

            // 4. Duplicate Therapy & Drug-Drug Interaction Checks
            var activePrescriptions = patient.Prescriptions
                .Where(p => p.Status == PrescriptionStatus.Issued || p.Status == PrescriptionStatus.Dispensed || p.Status == PrescriptionStatus.PartiallyDispensed)
                .ToList();

            var activeItems = activePrescriptions.SelectMany(p => p.Items).ToList();
            var allInteractions = await _context.DrugInteractions.ToListAsync();

            var newMedicines = medicinesMap.Values.ToList();

            foreach (var newMed in newMedicines)
            {
                // A. Check against Active Medications (Duplicates & Interactions)
                foreach (var activeItem in activeItems)
                {
                    var activeMed = activeItem.Medicine;
                    if (activeMed == null) continue;

                    // 1. Duplicate Check
                    if (activeMed.MedicineId == newMed.MedicineId)
                    {
                        result.Warnings.Add($"Duplicate Therapy: Patient is already prescribed {newMed.MedicineName} in Prescription #{activeItem.Prescription.PrescriptionNumber}.");
                        result.RequiresOverride = true;
                    }
                    else if (newMed.GenericName != null && activeMed.GenericName != null && 
                             newMed.GenericName.Name.Equals(activeMed.GenericName.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Warnings.Add($"Generic Duplicate: Patient is taking {activeMed.MedicineName}, which has the same generic name ({newMed.GenericName.Name}) as {newMed.MedicineName}.");
                        result.RequiresOverride = true;
                    }

                    // 2. Interaction Check (New med vs Active med)
                    CheckAndAddInteraction(newMed, activeMed, allInteractions, result);
                }
            }

            // B. Check interactions among items in the NEW prescription
            for (int i = 0; i < newMedicines.Count; i++)
            {
                for (int j = i + 1; j < newMedicines.Count; j++)
                {
                    CheckAndAddInteraction(newMedicines[i], newMedicines[j], allInteractions, result);
                }
            }

            // 5. Inventory Stock Check
            foreach (var item in prescription.Items)
            {
                if (!medicinesMap.TryGetValue(item.MedicineId, out var medicine)) continue;

                var totalAvailable = await _context.MedicineBatches
                    .Where(mb => mb.MedicineId == item.MedicineId && mb.ExpiryDate > DateTime.UtcNow)
                    .SumAsync(mb => mb.QuantityAvailable);

                if (totalAvailable == 0)
                {
                    result.Errors.Add($"{medicine.MedicineName}: Stock is empty.");
                    result.IsValid = false;
                }
                else if (item.Quantity > totalAvailable)
                {
                    result.Errors.Add($"{medicine.MedicineName}: Cannot prescribe more than available stock ({totalAvailable}).");
                    result.IsValid = false;
                }
            }

            return result;
        }

        private string NormalizeGenericName(string? name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            return name.Trim().ToLowerInvariant();
        }

        private void CheckAndAddInteraction(Medicine medA, Medicine medB, List<DrugInteraction> interactions, ValidationResult result)
        {
            var genA = NormalizeGenericName(medA.GenericName?.Name);
            var genB = NormalizeGenericName(medB.GenericName?.Name);
            
            if (string.IsNullOrEmpty(genA) || string.IsNullOrEmpty(genB)) return;

            var interaction = interactions.FirstOrDefault(i =>
                (NormalizeGenericName(i.GenericNameA) == genA && NormalizeGenericName(i.GenericNameB) == genB) ||
                (NormalizeGenericName(i.GenericNameA) == genB && NormalizeGenericName(i.GenericNameB) == genA)
            );

            if (interaction != null)
            {
                string message = $"Drug Interaction: {medA.MedicineName} and {medB.MedicineName}. {interaction.Description} Severity: {interaction.Severity}.";
                if (interaction.Severity == SeverityLevel.Severe)
                {
                    result.Errors.Add(message);
                    result.IsValid = false;
                }
                else
                {
                    result.Warnings.Add(message);
                    result.RequiresOverride = true;
                }
            }
        }

        public async Task<Prescription> IssuePrescriptionAsync(Prescription prescription)
        {
            var validation = await ValidatePrescriptionAsync(prescription);
            if (!validation.IsValid)
            {
                throw new Exception("Prescription validation failed: " + string.Join(", ", validation.Errors));
            }

            prescription.Status = PrescriptionStatus.Issued;
            prescription.IssuedAt = DateTime.UtcNow;

            await _context.Prescriptions.AddAsync(prescription);
            await _context.SaveChangesAsync();

            // Notify pharmacists about new prescription
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "System", $"New Prescription Issued: #{prescription.PrescriptionNumber.Substring(0, 8)} for Patient #{prescription.PatientId}");

            return prescription;
        }

        public async Task<IEnumerable<Prescription>> GetPrescriptionsForPatientAsync(int patientId)
        {
            return await _context.Prescriptions
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                .ThenInclude(pi => pi.Medicine)
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.IssuedAt)
                .ToListAsync();
        }
    }
}
