using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SPMD.Pages.Inventory
{
    [Authorize(Roles = "Pharmacist,Admin,Doctor,SuperAdmin")]
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Medicine> Medicines { get; set; } = new();
        public List<Medicine> AllMedicines { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string StatusFilter { get; set; } = "all";

        // KPI & Financial Metrics
        public int TotalMedicinesCount { get; set; }
        public int TotalBatchesCount { get; set; }
        public int TotalStockUnits { get; set; }
        public int ExpiringSoonCount { get; set; }
        public int ExpiredCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int ArchivedBatchesCount { get; set; }
        public int SoldOutBatchesCount { get; set; }
        public decimal TotalInventoryValuation { get; set; }

        // Profit & Loss Metrics
        public decimal TotalRealizedProfit { get; set; }
        public decimal TotalExpiredLoss { get; set; }
        public decimal NetProfitAndLoss { get; set; }
        public int TotalUnitsSold { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync(string? searchTerm, string? statusFilter)
        {
            SearchTerm = searchTerm;
            StatusFilter = !string.IsNullOrWhiteSpace(statusFilter) ? statusFilter.Trim().ToLower() : "all";

            var now = DateTime.UtcNow;
            var thirtyDays = now.AddDays(30);

            // Auto-archive lifecycle transition:
            // 1. Unexpired batches with 0 quantity -> auto-mark as Exhausted (Sold Out)
            // 2. Batches past expiry date with status Available -> auto-mark as Expired (Loss Write-Off)
            var batchesToUpdate = await _context.MedicineBatches
                .Where(b => ((b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated) && b.QuantityAvailable == 0) || 
                            ((b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated) && b.ExpiryDate <= now))
                .ToListAsync();

            if (batchesToUpdate.Any())
            {
                foreach (var b in batchesToUpdate)
                {
                    if (b.ExpiryDate <= now)
                    {
                        b.Status = BatchStatus.Expired;
                    }
                    else if (b.QuantityAvailable == 0)
                    {
                        b.Status = BatchStatus.Exhausted;
                    }
                }
                await _context.SaveChangesAsync();
            }

            var baseQuery = _context.Medicines
                .Include(m => m.Batches)
                    .ThenInclude(b => b.Supplier)
                .Include(m => m.Batches)
                    .ThenInclude(b => b.GoodsReceipt)
                .Include(m => m.GenericName)
                .Include(m => m.Brand)
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .AsQueryable();

            AllMedicines = await baseQuery.OrderBy(m => m.MedicineName).ToListAsync();

            // Calculate overall inventory KPIs & Financial Analytics
            TotalMedicinesCount = AllMedicines.Count;
            var allBatches = AllMedicines.SelectMany(m => m.Batches).ToList();
            
            // Active batches: Available, Allocated, or Received dock stock & unexpired
            var activeBatches = allBatches.Where(b => (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received) && b.ExpiryDate > now && b.QuantityAvailable > 0).ToList();
            TotalBatchesCount = activeBatches.Count;
            TotalStockUnits = activeBatches.Sum(b => b.QuantityAvailable);
            
            ExpiringSoonCount = activeBatches.Count(b => b.ExpiryDate <= thirtyDays);
            ExpiredCount = allBatches.Count(b => b.IsExpired);
            OutOfStockCount = AllMedicines.Count(m => m.Batches.Where(b => b.ExpiryDate > now && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received)).Sum(b => b.QuantityAvailable) == 0);
            
            ArchivedBatchesCount = allBatches.Count(b => b.IsArchived);
            SoldOutBatchesCount = allBatches.Count(b => b.Status == BatchStatus.Exhausted);
            
            TotalInventoryValuation = activeBatches.Sum(b => b.QuantityAvailable * (b.SellingPrice ?? (b.UnitCost > 0 ? b.UnitCost : 0m)));

            // Financial P&L:
            TotalUnitsSold = allBatches.Sum(b => b.SoldQuantity);
            TotalRealizedProfit = allBatches.Sum(b => b.RealizedProfit);
            TotalExpiredLoss = allBatches.Sum(b => b.ExpiredLoss);
            NetProfitAndLoss = TotalRealizedProfit - TotalExpiredLoss;

            var query = baseQuery;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(m => m.MedicineName.ToLower().Contains(term) || 
                                       (m.GenericName != null && m.GenericName.Name.ToLower().Contains(term)) || 
                                       (m.Brand != null && m.Brand.Name.ToLower().Contains(term)) ||
                                       m.Batches.Any(b => b.SystemBatchNumber.ToLower().Contains(term) || (b.ManufacturerBatchNumber != null && b.ManufacturerBatchNumber.ToLower().Contains(term))));
            }

            var list = await query.ToListAsync();

            // Apply dropdown filter logic
            if (StatusFilter == "in_stock")
            {
                list = list.Where(m => m.Batches.Where(b => b.ExpiryDate > now && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received)).Sum(b => b.QuantityAvailable) > 0).ToList();
            }
            else if (StatusFilter == "low_stock")
            {
                list = list.Where(m => {
                    var avail = m.Batches.Where(b => b.ExpiryDate > now && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received)).Sum(b => b.QuantityAvailable);
                    return avail > 0 && avail <= m.StockThreshold;
                }).ToList();
            }
            else if (StatusFilter == "expiring_soon")
            {
                list = list.Where(m => m.Batches.Any(b => b.QuantityAvailable > 0 && b.ExpiryDate > now && b.ExpiryDate <= thirtyDays && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received))).ToList();
            }
            else if (StatusFilter == "expired")
            {
                list = list.Where(m => m.Batches.Any(b => b.IsExpired)).ToList();
            }
            else if (StatusFilter == "out_of_stock")
            {
                list = list.Where(m => m.Batches.Where(b => b.ExpiryDate > now && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received)).Sum(b => b.QuantityAvailable) == 0).ToList();
            }
            else if (StatusFilter == "archived")
            {
                list = list.Where(m => m.Batches.Any(b => b.IsArchived)).ToList();
            }

            Medicines = list;
        }

        public async Task<IActionResult> OnPostRetireBatchAsync(int batchId)
        {
            var batch = await _context.MedicineBatches.Include(b => b.Medicine).FirstOrDefaultAsync(b => b.MedicineBatchId == batchId);
            if (batch != null)
            {
                var now = DateTime.UtcNow;
                if (batch.ExpiryDate <= now)
                {
                    batch.Status = BatchStatus.Expired; // Written off as expired loss
                    TempData["SuccessMessage"] = $"Batch {batch.SystemBatchNumber} for {batch.Medicine?.MedicineName} was archived as an Expired Loss write-off (Loss: Rs. {batch.ExpiredLoss:N2}).";
                }
                else
                {
                    batch.QuantityAvailable = 0;
                    batch.Status = BatchStatus.Exhausted; // Marked as sold/decommissioned
                    TempData["SuccessMessage"] = $"Batch {batch.SystemBatchNumber} for {batch.Medicine?.MedicineName} was archived and marked as Sold / Decommissioned.";
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { searchTerm = SearchTerm, statusFilter = StatusFilter });
        }

        public async Task<IActionResult> OnPostCreateOutOfStockPOAsync()
        {
            var now = DateTime.UtcNow;
            var allMeds = await _context.Medicines
                .Include(m => m.Batches)
                .Include(m => m.Brand)
                .ToListAsync();

            var outOfStockMeds = allMeds
                .Where(m => m.Batches.Where(b => b.ExpiryDate > now && b.Status == BatchStatus.Available).Sum(b => b.QuantityAvailable) == 0)
                .ToList();

            if (!outOfStockMeds.Any())
            {
                TempData["ErrorMessage"] = "No out-of-stock medications detected. All formulations have active inventory.";
                return RedirectToPage(new { searchTerm = SearchTerm, statusFilter = StatusFilter });
            }

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.IsActive) 
                           ?? await _context.Suppliers.FirstOrDefaultAsync();

            if (supplier == null)
            {
                TempData["ErrorMessage"] = "Cannot create Purchase Order: No active supplier found in master data.";
                return RedirectToPage(new { searchTerm = SearchTerm, statusFilter = StatusFilter });
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            User? currentUser = null;
            if (int.TryParse(userIdClaim, out int uid) && uid > 0)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.UserId == uid);
            }
            if (currentUser == null)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync();
            }
            if (currentUser == null)
            {
                TempData["ErrorMessage"] = "Unauthorized: No valid user profile detected.";
                return RedirectToPage(new { searchTerm = SearchTerm, statusFilter = StatusFilter });
            }

            var po = new PurchaseOrder
            {
                SupplierId = supplier.SupplierId,
                CreatedByUserId = currentUser.UserId,
                OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                OrderDate = DateTime.UtcNow,
                Status = PurchaseOrderStatus.Sent,
                Items = outOfStockMeds.Select(m => new PurchaseOrderItem
                {
                    MedicineId = m.MedicineId,
                    QuantityOrdered = Math.Max(m.StockThreshold * 2, 50),
                    UnitCost = m.PricePerUnit > 0 ? Math.Round(m.PricePerUnit * 0.75m, 2) : 10m
                }).ToList()
            };

            _context.PurchaseOrders.Add(po);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Auto-generated Purchase Order #{po.OrderNumber} with {outOfStockMeds.Count} out-of-stock item(s) for supplier '{supplier.Name}'.";
            return RedirectToPage("/Pharmacist/MasterData/Demand");
        }

        public async Task<IActionResult> OnPostRequestMedicineAsync(int medicineId, int quantity, string clinicalReason)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim, out int userId))
            {
                var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
                if (doctor != null)
                {
                    var request = new MedicineRequest
                    {
                        MedicineId = medicineId,
                        DoctorId = doctor.DoctorId,
                        RequestedQuantity = quantity,
                        ClinicalReason = clinicalReason,
                        Status = RequestStatus.Pending,
                        RequestedAt = DateTime.UtcNow
                    };

                    _context.MedicineRequests.Add(request);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Emergency medicine request logged and sent to pharmacy queue.";
                }
            }
            return RedirectToPage(new { searchTerm = SearchTerm, statusFilter = StatusFilter });
        }
    }
}
