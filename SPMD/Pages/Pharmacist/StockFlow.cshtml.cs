using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SPMD.Pages.Pharmacist
{
    [Authorize(Roles = "Pharmacist,Admin,SuperAdmin")]
    public class StockFlowModel : PageModel
    {
        private readonly AppDbContext _context;

        public StockFlowModel(AppDbContext context)
        {
            _context = context;
        }

        // Active Tab
        public string ActiveTab { get; set; } = "capital";

        // Inflow Data
        public List<PurchaseOrder> PendingPurchaseOrders { get; set; } = new(); // Yet to come
        public List<GoodsReceipt> ReceivedGoodsReceipts { get; set; } = new(); // Already come
        public List<MedicineBatch> StagedBatches { get; set; } = new(); // Received at dock, awaiting shelf allocation

        // Outflow Data
        public List<Prescription> PendingPrescriptions { get; set; } = new(); // Yet to leave
        public List<DispensingRecord> CompletedDispensingRecords { get; set; } = new(); // Already left

        // Stock Deficit Items
        public List<StockDeficitItem> DeficitItems { get; set; } = new();

        // Unified Movement Ledger
        public List<StockMovementLedgerItem> MovementLedger { get; set; } = new();

        // Financial & Capital Planning Metrics
        public decimal PendingPOCommittedCapital { get; set; } // Money required to settle pending POs
        public decimal ReceivedPOGoodsValue { get; set; } // Money settled for received POs
        public decimal PendingPrescriptionProjectedRevenue { get; set; } // Expected revenue from pending dispensing
        public decimal CompletedDispensingRealizedRevenue { get; set; } // Realized revenue from completed dispensing
        public decimal ReplenishmentDeficitCapital { get; set; } // Money required to restock deficit items
        public decimal TotalActiveInventoryValuation { get; set; } // Value of physical inventory on hand
        public decimal NetWorkingCapitalPosition { get; set; } // Total Assets - Committed Payables

        public class StockDeficitItem
        {
            public int MedicineId { get; set; }
            public string MedicineCode { get; set; } = string.Empty;
            public string MedicineName { get; set; } = string.Empty;
            public string? BrandName { get; set; }
            public int CurrentStock { get; set; }
            public int TargetStockLevel { get; set; }
            public int DeficitUnits { get; set; }
            public decimal EstimatedUnitCost { get; set; }
            public decimal CapitalRequired => DeficitUnits * EstimatedUnitCost;
            public int? PreferredSupplierId { get; set; }
            public string? PreferredSupplierName { get; set; }
        }

        public class StockMovementLedgerItem
        {
            public DateTime Timestamp { get; set; }
            public string MovementType { get; set; } = string.Empty; // "INFLOW" or "OUTFLOW"
            public string ReferenceNumber { get; set; } = string.Empty;
            public string CounterpartyName { get; set; } = string.Empty; // Supplier or Patient
            public string MedicineCode { get; set; } = string.Empty;
            public string MedicineName { get; set; } = string.Empty;
            public string BatchNumber { get; set; } = string.Empty;
            public int QuantityChange { get; set; } // Positive for in, negative for out
            public decimal UnitPrice { get; set; }
            public decimal TotalValue => Math.Abs(QuantityChange) * UnitPrice;
            public string PerformedBy { get; set; } = string.Empty;
        }

        public async Task OnGetAsync(string? tab)
        {
            ActiveTab = !string.IsNullOrWhiteSpace(tab) ? tab.ToLower() : "capital";

            var now = DateTime.UtcNow;

            // 1. INFLOW: Pending (Yet to Come) & Received (Already Come)
            PendingPurchaseOrders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.CreatedByUser)
                .Include(po => po.Items)
                    .ThenInclude(poi => poi.Medicine)
                .Where(po => po.Status == PurchaseOrderStatus.Sent || po.Status == PurchaseOrderStatus.Draft || po.Status == PurchaseOrderStatus.PartiallyReceived)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();

            ReceivedGoodsReceipts = await _context.GoodsReceipts
                .Include(gr => gr.Supplier)
                .Include(gr => gr.PurchaseOrder)
                .Include(gr => gr.ReceivedByUser)
                .Include(gr => gr.Batches)
                    .ThenInclude(b => b.Medicine)
                .OrderByDescending(gr => gr.ReceivedDate)
                .Take(50)
                .ToListAsync();

            StagedBatches = await _context.MedicineBatches
                .Include(b => b.Medicine)
                .Include(b => b.Supplier)
                .Include(b => b.GoodsReceipt)
                .Where(b => b.Status == BatchStatus.Received && b.QuantityAvailable > 0)
                .OrderByDescending(b => b.ReceivedAt)
                .ToListAsync();

            PendingPOCommittedCapital = PendingPurchaseOrders.Sum(po => po.Items.Sum(i => i.QuantityOrdered * i.UnitCost));
            ReceivedPOGoodsValue = ReceivedGoodsReceipts.Sum(gr => gr.TotalInvoiceAmount);

            // 2. OUTFLOW: Pending (Yet to Leave) & Completed (Already Left)
            PendingPrescriptions = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                    .ThenInclude(pi => pi.Medicine)
                        .ThenInclude(m => m.Batches)
                .Where(p => p.Status == PrescriptionStatus.Issued || p.Status == PrescriptionStatus.PartiallyDispensed)
                .OrderByDescending(p => p.IssuedAt)
                .ToListAsync();

            CompletedDispensingRecords = await _context.DispensingRecords
                .Include(dr => dr.Patient)
                .Include(dr => dr.Pharmacist)
                .Include(dr => dr.Doctor)
                .Include(dr => dr.PrescriptionItem!)
                    .ThenInclude(pi => pi.Medicine)
                .OrderByDescending(dr => dr.DispensedAt)
                .Take(50)
                .ToListAsync();

            PendingPrescriptionProjectedRevenue = PendingPrescriptions.Sum(p => p.Items.Sum(pi =>
            {
                decimal price = pi.Medicine?.PricePerUnit ?? 0m;
                var nextBatch = pi.Medicine?.Batches.Where(b => b.ExpiryDate > now && b.QuantityAvailable > 0 && b.Status == BatchStatus.Available).OrderBy(b => b.ExpiryDate).FirstOrDefault();
                if (nextBatch != null && nextBatch.SellingPrice.HasValue) price = nextBatch.SellingPrice.Value;
                return (decimal)pi.Quantity * price;
            }));

            CompletedDispensingRealizedRevenue = CompletedDispensingRecords.Sum(dr =>
            {
                decimal price = dr.PrescriptionItem?.Medicine?.PricePerUnit ?? 0m;
                return (decimal)dr.QuantityDispensed * price;
            });

            // 3. Current Physical Inventory & Deficit Capital Calculation
            var allMedicines = await _context.Medicines
                .Include(m => m.Brand)
                .Include(m => m.Batches)
                    .ThenInclude(b => b.Supplier)
                .ToListAsync();

            var activeBatches = allMedicines.SelectMany(m => m.Batches)
                .Where(b => b.ExpiryDate > now && b.QuantityAvailable > 0 && b.Status == BatchStatus.Available)
                .ToList();

            TotalActiveInventoryValuation = activeBatches.Sum(b => b.QuantityAvailable * (b.SellingPrice ?? (b.UnitCost > 0 ? b.UnitCost : 0m)));

            DeficitItems = allMedicines.Select(m =>
            {
                var availStock = m.Batches.Where(b => b.ExpiryDate > now && b.QuantityAvailable > 0 && b.Status == BatchStatus.Available).Sum(b => b.QuantityAvailable);
                var target = Math.Max(m.TargetStockLevel, m.StockThreshold * 2);
                var deficit = Math.Max(0, target - availStock);
                var lastBatch = m.Batches.OrderByDescending(b => b.ReceivedAt).FirstOrDefault();
                decimal cost = (lastBatch != null && lastBatch.UnitCost > 0) ? lastBatch.UnitCost : (m.PricePerUnit > 0 ? Math.Round(m.PricePerUnit * 0.75m, 2) : 10m);
                var supp = lastBatch?.Supplier ?? m.Batches.Where(b => b.Supplier != null).Select(b => b.Supplier).FirstOrDefault();

                return new StockDeficitItem
                {
                    MedicineId = m.MedicineId,
                    MedicineCode = m.MedicineCode,
                    MedicineName = m.MedicineName,
                    BrandName = m.Brand?.Name,
                    CurrentStock = availStock,
                    TargetStockLevel = target,
                    DeficitUnits = deficit,
                    EstimatedUnitCost = cost,
                    PreferredSupplierId = supp?.SupplierId,
                    PreferredSupplierName = supp?.Name ?? "Primary Supplier"
                };
            }).Where(d => d.DeficitUnits > 0).OrderByDescending(d => d.CapitalRequired).ToList();

            ReplenishmentDeficitCapital = DeficitItems.Sum(d => d.CapitalRequired);
            NetWorkingCapitalPosition = (TotalActiveInventoryValuation + PendingPrescriptionProjectedRevenue) - PendingPOCommittedCapital;

            // 4. Build Unified Movement Ledger
            var ledger = new List<StockMovementLedgerItem>();

            // Add GRN inflows
            foreach (var grn in ReceivedGoodsReceipts)
            {
                foreach (var batch in grn.Batches)
                {
                    ledger.Add(new StockMovementLedgerItem
                    {
                        Timestamp = grn.ReceivedDate,
                        MovementType = "INFLOW",
                        ReferenceNumber = grn.ReceiptNumber,
                        CounterpartyName = grn.Supplier?.Name ?? "Supplier",
                        MedicineCode = batch.Medicine?.MedicineCode ?? "M-000",
                        MedicineName = batch.Medicine?.MedicineName ?? "Medicine",
                        BatchNumber = batch.SystemBatchNumber,
                        QuantityChange = batch.InitialQuantity,
                        UnitPrice = batch.UnitCost,
                        PerformedBy = grn.ReceivedByUser?.Email ?? "Pharmacist"
                    });
                }
            }

            // Add Dispensing outflows
            foreach (var dr in CompletedDispensingRecords)
            {
                ledger.Add(new StockMovementLedgerItem
                {
                    Timestamp = dr.DispensedAt,
                    MovementType = "OUTFLOW",
                    ReferenceNumber = $"DISP-#{dr.DispensingRecordId:D4}",
                    CounterpartyName = dr.Patient != null ? $"{dr.Patient.FirstName} {dr.Patient.LastName}" : "Walk-in Patient",
                    MedicineCode = dr.PrescriptionItem?.Medicine?.MedicineCode ?? "M-000",
                    MedicineName = dr.PrescriptionItem?.Medicine?.MedicineName ?? "Medicine",
                    BatchNumber = dr.batchNumber,
                    QuantityChange = -((int)dr.QuantityDispensed),
                    UnitPrice = dr.PrescriptionItem?.Medicine?.PricePerUnit ?? 0m,
                    PerformedBy = dr.Pharmacist != null ? $"{dr.Pharmacist.FirstName} {dr.Pharmacist.LastName} (Ph)" : "Pharmacist"
                });
            }

            MovementLedger = ledger.OrderByDescending(l => l.Timestamp).Take(100).ToList();
        }
    }
}
