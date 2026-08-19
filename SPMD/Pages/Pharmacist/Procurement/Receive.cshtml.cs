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

namespace SPMD.Pages.Pharmacist.Procurement
{
    [Authorize(Roles = "Pharmacist,Admin,SuperAdmin")]
    public class ReceiveModel : PageModel
    {
        private readonly AppDbContext _context;

        public ReceiveModel(AppDbContext context)
        {
            _context = context;
        }

        public PurchaseOrder? PurchaseOrder { get; set; }

        // Part A: Transport & Supply Chain Documentation
        [BindProperty]
        public string InvoiceNumber { get; set; } = string.Empty;

        [BindProperty]
        public DateTime? InvoiceDate { get; set; } = DateTime.UtcNow;

        [BindProperty]
        public string? GeneralRemarks { get; set; }

        [BindProperty]
        public List<ReceiveItemInput> ReceiveItems { get; set; } = new();

        public class ReceiveItemInput
        {
            public int PurchaseOrderItemId { get; set; }
            public int MedicineId { get; set; }
            public string MedicineName { get; set; } = string.Empty;
            public string MedicineCode { get; set; } = string.Empty;
            public string DosageForm { get; set; } = string.Empty;
            public string PackSize { get; set; } = string.Empty;
            public int RequestedQuantity { get; set; }
            
            // Accepted vs Returned breakdown
            public int AcceptedQuantity { get; set; }
            public int ReturnedQuantity { get; set; }
            
            public string ManufacturerBatchNumber { get; set; } = string.Empty;
            public DateTime? ManufacturingDate { get; set; } = DateTime.UtcNow.AddMonths(-1);
            public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.AddYears(2);
            public decimal UnitPrice { get; set; }
            public decimal SellingPrice { get; set; }

            // Return / Damage Logging (Required if ReturnedQuantity > 0)
            public ReturnReason ReturnReason { get; set; } = ReturnReason.DamagedInTransit;
            public string? ReturnRemarks { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int poId)
        {
            PurchaseOrder = await _context.PurchaseOrders
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(p => p.PurchaseOrderId == poId);

            if (PurchaseOrder == null || (PurchaseOrder.Status != PurchaseOrderStatus.Sent && PurchaseOrder.Status != PurchaseOrderStatus.Draft))
            {
                TempData["ErrorMessage"] = "Purchase Order not found or is already completed.";
                return RedirectToPage("/Pharmacist/StockFlow");
            }

            var rnd = new Random();
            foreach (var item in PurchaseOrder.Items)
            {
                decimal cost = item.UnitCost;
                decimal sellPrice = item.Medicine?.PricePerUnit > 0 ? item.Medicine.PricePerUnit : (cost > 0 ? Math.Round(cost * 1.25m, 2) : 0m);

                string autoLot = $"LOT-M{item.MedicineId:D3}-{DateTime.UtcNow:yyyyMMdd}-{rnd.Next(1000, 9999)}";

                ReceiveItems.Add(new ReceiveItemInput
                {
                    PurchaseOrderItemId = item.PurchaseOrderItemId,
                    MedicineId = item.MedicineId,
                    MedicineName = item.Medicine?.MedicineName ?? "Medicine",
                    MedicineCode = item.Medicine?.MedicineCode ?? $"M-{item.MedicineId:D3}",
                    DosageForm = item.Medicine?.DosageForm ?? "Unit",
                    PackSize = item.Medicine?.PackSize ?? "Standard Pack",
                    RequestedQuantity = item.QuantityOrdered,
                    AcceptedQuantity = item.QuantityOrdered,
                    ReturnedQuantity = 0,
                    UnitPrice = cost,
                    SellingPrice = sellPrice,
                    ManufacturerBatchNumber = autoLot,
                    ManufacturingDate = DateTime.UtcNow.AddMonths(-1),
                    ExpiryDate = DateTime.UtcNow.AddYears(2),
                    ReturnReason = ReturnReason.DamagedInTransit
                });
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int poId)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            User? currentUser = null;
            if (int.TryParse(userIdClaim, out int uid) && uid > 0)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.UserId == uid);
            }
            if (currentUser == null && !string.IsNullOrEmpty(User.Identity?.Name))
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == User.Identity.Name);
            }
            if (currentUser == null)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync();
            }
            if (currentUser == null) return Unauthorized();

            var po = await _context.PurchaseOrders
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PurchaseOrderId == poId);

            if (po == null) return RedirectToPage("/Pharmacist/StockFlow");

            // Validate that if ReturnedQuantity > 0, ReturnRemarks is provided
            foreach (var input in ReceiveItems)
            {
                if (input.ReturnedQuantity > 0 && string.IsNullOrWhiteSpace(input.ReturnRemarks))
                {
                    ModelState.AddModelError("", $"Please enter a return remark explaining why {input.ReturnedQuantity} unit(s) of {input.MedicineName} were returned.");
                    PurchaseOrder = await _context.PurchaseOrders.Include(p => p.Supplier).Include(p => p.Items).ThenInclude(i => i.Medicine).FirstOrDefaultAsync(p => p.PurchaseOrderId == poId);
                    return Page();
                }
            }

            decimal totalAcceptedAmount = ReceiveItems.Sum(i => i.AcceptedQuantity * i.UnitPrice);
            decimal totalReturnedAmount = ReceiveItems.Sum(i => i.ReturnedQuantity * i.UnitPrice);

            bool hasReturns = ReceiveItems.Any(i => i.ReturnedQuantity > 0);
            bool allRejected = ReceiveItems.All(i => i.AcceptedQuantity == 0 && i.ReturnedQuantity > 0);

            var grn = new GoodsReceipt
            {
                ReceiptNumber = $"GRN-{DateTime.UtcNow:yyyyMMdd}-{po.PurchaseOrderId}",
                PurchaseOrderId = po.PurchaseOrderId,
                SupplierId = po.SupplierId,
                SupplierInvoiceNumber = !string.IsNullOrWhiteSpace(InvoiceNumber) ? InvoiceNumber.Trim() : $"INV-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(100, 999)}",
                SupplierInvoiceDate = InvoiceDate ?? DateTime.UtcNow,
                ReceivedDate = DateTime.UtcNow,
                ReceivedByUserId = currentUser.UserId,
                TotalInvoiceAmount = totalAcceptedAmount,
                TotalReturnedAmount = totalReturnedAmount,
                GeneralRemarks = GeneralRemarks,
                Status = allRejected 
                    ? GoodsReceiptStatus.Rejected 
                    : (hasReturns ? GoodsReceiptStatus.PartiallyAcceptedWithReturns : GoodsReceiptStatus.FullyAccepted)
            };

            _context.GoodsReceipts.Add(grn);

            var createdBatches = new List<MedicineBatch>();
            var rnd = new Random();

            foreach (var input in ReceiveItems)
            {
                // Stage 1: Create Batch with Received Status (Staging Area at Dock)
                if (input.AcceptedQuantity > 0)
                {
                    int existingCount = await _context.MedicineBatches.IgnoreQueryFilters().CountAsync(b => b.MedicineId == input.MedicineId);
                    int seq = existingCount + 1;
                    string systemBatchNumber = $"BATC-M-{input.MedicineId:D3}-{seq:D5}";
                    
                    while (await _context.MedicineBatches.IgnoreQueryFilters().AnyAsync(b => b.SystemBatchNumber == systemBatchNumber))
                    {
                        seq++;
                        systemBatchNumber = $"BATC-M-{input.MedicineId:D3}-{seq:D5}";
                    }

                    // Ensure unique auto-generated Manufacturer Lot Number
                    string lotNumber = !string.IsNullOrWhiteSpace(input.ManufacturerBatchNumber) 
                        ? input.ManufacturerBatchNumber.Trim() 
                        : $"LOT-M{input.MedicineId:D3}-{DateTime.UtcNow:yyyyMMdd}-{rnd.Next(1000, 9999)}";

                    while (await _context.MedicineBatches.IgnoreQueryFilters().AnyAsync(b => b.ManufacturerBatchNumber == lotNumber))
                    {
                        lotNumber = $"LOT-M{input.MedicineId:D3}-{DateTime.UtcNow:yyyyMMdd}-{rnd.Next(1000, 9999)}";
                    }

                    var batch = new MedicineBatch
                    {
                        MedicineId = input.MedicineId,
                        SupplierId = po.SupplierId,
                        SystemBatchNumber = systemBatchNumber,
                        ManufacturerBatchNumber = lotNumber,
                        ManufacturingDate = input.ManufacturingDate,
                        ExpiryDate = input.ExpiryDate,
                        InitialQuantity = input.AcceptedQuantity,
                        QuantityAvailable = input.AcceptedQuantity,
                        UnitCost = input.UnitPrice,
                        SellingPrice = input.SellingPrice > 0 ? input.SellingPrice : Math.Round(input.UnitPrice * 1.25m, 2),
                        Location = $"Receiving Dock ({po.DestinationStore ?? "Staging Area"})",
                        Status = BatchStatus.Received, // Stage 1: Received, awaiting Stage 2: Shelf Allocation
                        ReceivedAt = DateTime.UtcNow,
                        GoodsReceipt = grn
                    };
                    
                    _context.MedicineBatches.Add(batch);
                    createdBatches.Add(batch);
                }

                if (input.ReturnedQuantity > 0)
                {
                    var returnRecord = new GoodsReceiptReturn
                    {
                        GoodsReceipt = grn,
                        PurchaseOrderItemId = input.PurchaseOrderItemId,
                        MedicineId = input.MedicineId,
                        QuantityOrdered = input.RequestedQuantity,
                        QuantityAccepted = input.AcceptedQuantity,
                        QuantityReturned = input.ReturnedQuantity,
                        UnitCost = input.UnitPrice,
                        Reason = input.ReturnReason,
                        ReturnRemarks = input.ReturnRemarks ?? "Returned during receipt verification",
                        ReportedAt = DateTime.UtcNow,
                        ReportedByUserId = currentUser.UserId
                    };

                    _context.GoodsReceiptReturns.Add(returnRecord);
                }
            }

            po.Status = allRejected ? PurchaseOrderStatus.ClosedShort : PurchaseOrderStatus.FullyReceived;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Goods Receipt #{grn.ReceiptNumber} verified successfully! {createdBatches.Count} batch(es) marked as RECEIVED at dock with unique lot numbers. Please proceed to Storage Put-Away to allocate them into shelves.";
            return RedirectToPage("/Inventory/Allocate");
        }
    }
}
