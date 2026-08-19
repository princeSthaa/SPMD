using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Data.Repositories;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.SignalR;
using SPMD.Hubs;

namespace SPMD.Services
{
    public class DispensingService : BaseService<DispensingRecord>
    {
        private readonly AppDbContext _context;
        private readonly AuditService _auditService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public DispensingService(IRepository<DispensingRecord> repository, AppDbContext context, AuditService auditService, IHubContext<NotificationHub> hubContext) 
            : base(repository)
        {
            _context = context;
            _auditService = auditService;
            _hubContext = hubContext;
        }

        public async Task<bool> DispenseMedicationAsync(int prescriptionItemId, int? pharmacistId, int? doctorId, int dispensedByUserId, double quantityToDispense, string userId, string role = "Pharmacist")
        {
            int retryCount = 3;
            while (retryCount > 0)
            {
                // Only start a transaction if one isn't already active
                bool isOuterTransaction = _context.Database.CurrentTransaction == null;
                using var transaction = isOuterTransaction ? await _context.Database.BeginTransactionAsync() : null;

                try
                {
                    // 1. Fetch Prescription Item with Medicine, Batches, and existing Dispensing Records
                    var item = await _context.PrescriptionItems
                        .Include(pi => pi.Medicine)
                        .ThenInclude(m => m.Batches)
                        .Include(pi => pi.DispensingRecords)
                        .Include(pi => pi.Prescription)
                        .ThenInclude(p => p.Items)
                        .FirstOrDefaultAsync(pi => pi.PrescriptionItemId == prescriptionItemId);

                    if (item == null || item.Prescription.Status == PrescriptionStatus.Cancelled)
                    {
                        return false;
                    }

                    if (item.Status == PrescriptionStatus.Dispensed) return true;

                    // 2. Clinical Safety Check: Expired Stock Validation
                    var now = DateTime.UtcNow;
                    var expiredBatches = item.Medicine.Batches.Where(b => b.ExpiryDate <= now).ToList();

                    // Select Batches using FEFO (First Expired First Out)
                    // We only take strictly non-expired, active available or allocated batches with stock
                    var availableBatches = item.Medicine.Batches
                        .Where(b => b.ExpiryDate > now && b.QuantityAvailable > 0 && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated))
                        .OrderBy(b => b.ExpiryDate)
                        .ToList();

                    double alreadyDispensed = (double)item.DispensingRecords.Sum(dr => dr.QuantityDispensed);
                    double remainingRequested = (double)item.Quantity - alreadyDispensed;
                    
                    // Limit quantityToDispense to what is actually remaining in the prescription
                    double actualQuantityToDispense = Math.Min(quantityToDispense, remainingRequested);
                    
                    if (actualQuantityToDispense <= 0) return true;

                    if (availableBatches.Sum(b => b.QuantityAvailable) < actualQuantityToDispense)
                    {
                        if (availableBatches.Count == 0 && expiredBatches.Any())
                        {
                            throw new InvalidOperationException($"CRITICAL CLINICAL SAFETY VIOLATION: Cannot dispense {item.Medicine.MedicineName} [{item.Medicine.MedicineCode}]. All {expiredBatches.Count} batch(es) in inventory have expired. Under clinical protocol, expired medications cannot be sold or dispensed under any circumstances.");
                        }
                        
                        throw new InvalidOperationException($"Insufficient unexpired stock for {item.Medicine.MedicineName} [{item.Medicine.MedicineCode}]. Required: {actualQuantityToDispense} units, Active Available: {availableBatches.Sum(b => b.QuantityAvailable)} units.");
                    }

                    double remainingToDispense = actualQuantityToDispense;
                    decimal totalDispensedValue = 0m;
                    var batchLogDetails = new List<string>();
                    
                    foreach (var batch in availableBatches)
                    {
                        if (remainingToDispense <= 0) break;

                        int quantityFromBatch = (int)Math.Min((double)batch.QuantityAvailable, remainingToDispense);
                        if (quantityFromBatch <= 0) continue;

                        decimal batchUnitPrice = batch.SellingPrice ?? (batch.UnitCost > 0 ? batch.UnitCost : item.Medicine.PricePerUnit);
                        totalDispensedValue += (decimal)quantityFromBatch * batchUnitPrice;
                        batchLogDetails.Add($"{batch.SystemBatchNumber} ({quantityFromBatch} units @ Rs. {batchUnitPrice:N2})");

                        var record = new DispensingRecord
                        {
                            PrescriptionItemId = prescriptionItemId,
                            PharmacistId = pharmacistId,
                            DoctorId = doctorId,
                            DispensedByUserId = dispensedByUserId,
                            PatientId = item.Prescription.PatientId,
                            QuantityDispensed = quantityFromBatch,
                            batchNumber = batch.SystemBatchNumber,
                            ExpiryDate = batch.ExpiryDate,
                            DispensedAt = DateTime.UtcNow,
                            IsPartial = (alreadyDispensed + quantityFromBatch) < (double)item.Quantity
                        };

                        batch.QuantityAvailable -= quantityFromBatch;
                        if (batch.QuantityAvailable == 0)
                        {
                            batch.Status = BatchStatus.Exhausted;
                        }
                        remainingToDispense -= quantityFromBatch;

                        await _context.DispensingRecords.AddAsync(record);
                    }

                    // 3. Update Statuses
                    double totalNewDispensed = alreadyDispensed + actualQuantityToDispense;
                    
                    if (totalNewDispensed >= (double)item.Quantity)
                    {
                        item.Status = PrescriptionStatus.Dispensed;
                    }
                    else
                    {
                        item.Status = PrescriptionStatus.PartiallyDispensed;
                    }

                    // Update Overall Prescription Status
                    var allItems = item.Prescription.Items;
                    if (allItems.All(i => i.Status == PrescriptionStatus.Dispensed))
                    {
                        item.Prescription.Status = PrescriptionStatus.Dispensed;
                    }
                    else if (allItems.Any(i => i.Status == PrescriptionStatus.Dispensed || i.Status == PrescriptionStatus.PartiallyDispensed))
                    {
                        item.Prescription.Status = PrescriptionStatus.PartiallyDispensed;
                    }

                    await _context.SaveChangesAsync();

                    // 4. Audit Log
                    await _auditService.LogActionAsync(
                        userId, 
                        role, 
                        AuditAction.Dispense, 
                        "Medicine", 
                        item.MedicineId.ToString(), 
                        $"Dispensed {actualQuantityToDispense} units of {item.Medicine.MedicineName} [{item.Medicine.MedicineCode}] via FEFO Batches: {string.Join(", ", batchLogDetails)}. Total Amount: Rs. {totalDispensedValue:N2}."
                    );

                    // 5. Low Stock Check
                    var totalStock = item.Medicine.Batches
                        .Where(b => b.ExpiryDate > DateTime.UtcNow)
                        .Sum(b => b.QuantityAvailable);

                    if (totalStock <= item.Medicine.StockThreshold)
                    {
                        await _hubContext.Clients.All.SendAsync("ReceiveNotification", "System", $"Low Stock Alert: {item.Medicine.MedicineName} only has {totalStock} units remaining (Threshold: {item.Medicine.StockThreshold}).");
                    }

                    if (transaction != null) await transaction.CommitAsync();
                    return true;
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (transaction != null) await transaction.RollbackAsync();
                    retryCount--;
                    if (retryCount == 0) throw new Exception("The medication stock was updated by another process. Please refresh and try again.");
                    // Small delay before retry
                    await Task.Delay(100);
                }
                catch (Exception)
                {
                    if (transaction != null) await transaction.RollbackAsync();
                    throw;
                }
            }
            return false;
        }

        public async Task<bool> DirectDispenseAsync(int patientId, int doctorId, int pharmacistId, List<PrescriptionItem> items, string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var prescription = new Prescription
                {
                    PatientId = patientId,
                    DoctorId = doctorId,
                    PrescriptionNumber = "DIRECT-" + Guid.NewGuid().ToString().ToUpper().Substring(0, 6),
                    IssuedAt = DateTime.UtcNow,
                    Status = PrescriptionStatus.Issued, // Temp status to allow DispenseMedicationAsync to work
                    Notes = "[DIRECT CLINICAL DISPENSING]"
                };

                _context.Prescriptions.Add(prescription);
                await _context.SaveChangesAsync();

                foreach (var item in items)
                {
                    item.PrescriptionId = prescription.PrescriptionId;
                    _context.PrescriptionItems.Add(item);
                    await _context.SaveChangesAsync();

                    // Process each item using the shared FEFO logic
                    await DispenseMedicationAsync(item.PrescriptionItemId, pharmacistId, doctorId, int.Parse(userId), (double)item.Quantity, userId);
                }

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
