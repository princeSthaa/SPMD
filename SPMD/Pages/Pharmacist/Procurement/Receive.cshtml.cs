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

        [BindProperty]
        public string InvoiceNumber { get; set; } = string.Empty;

        [BindProperty]
        public List<ReceiveItemInput> ReceiveItems { get; set; } = new();

        public class ReceiveItemInput
        {
            public int PurchaseOrderItemId { get; set; }
            public int MedicineId { get; set; }
            public string MedicineName { get; set; } = string.Empty;
            public int RequestedQuantity { get; set; }
            
            public int ReceivedQuantity { get; set; }
            public string ManufacturerBatchNumber { get; set; } = string.Empty;
            public DateTime ExpiryDate { get; set; }
            public decimal UnitPrice { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int poId)
        {
            PurchaseOrder = await _context.PurchaseOrders
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(p => p.PurchaseOrderId == poId);

            if (PurchaseOrder == null || PurchaseOrder.Status != PurchaseOrderStatus.Sent)
            {
                return RedirectToPage("/Pharmacist/MasterData/Demand");
            }

            foreach (var item in PurchaseOrder.Items)
            {
                ReceiveItems.Add(new ReceiveItemInput
                {
                    PurchaseOrderItemId = item.PurchaseOrderItemId,
                    MedicineId = item.MedicineId,
                    MedicineName = item.Medicine.MedicineName,
                    RequestedQuantity = item.QuantityOrdered,
                    ReceivedQuantity = item.QuantityOrdered, // default to fully fulfilled
                    UnitPrice = item.UnitCost,
                    ExpiryDate = DateTime.UtcNow.AddYears(1)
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

            if (po == null || po.Status != PurchaseOrderStatus.Sent) return RedirectToPage("/Pharmacist/MasterData/Demand");

            var grn = new GoodsReceipt
            {
                ReceiptNumber = $"GRN-{DateTime.UtcNow:yyyyMMdd}-{po.PurchaseOrderId}",
                PurchaseOrderId = po.PurchaseOrderId,
                SupplierId = po.SupplierId,
                SupplierInvoiceNumber = InvoiceNumber,
                ReceivedDate = DateTime.UtcNow,
                ReceivedByUserId = currentUser.UserId,
                TotalInvoiceAmount = ReceiveItems.Sum(i => i.ReceivedQuantity * i.UnitPrice),
                Status = GoodsReceiptStatus.Verified
            };

            _context.GoodsReceipts.Add(grn);

            foreach (var input in ReceiveItems)
            {
                if (input.ReceivedQuantity > 0)
                {
                    var systemBatchNumber = $"SYS-{DateTime.UtcNow:yyMMdd}-{input.MedicineId}-{new Random().Next(1000, 9999)}";
                    
                    var batch = new MedicineBatch
                    {
                        MedicineId = input.MedicineId,
                        SystemBatchNumber = systemBatchNumber,
                        ManufacturerBatchNumber = input.ManufacturerBatchNumber,
                        InitialQuantity = input.ReceivedQuantity,
                        QuantityAvailable = input.ReceivedQuantity,
                        ExpiryDate = input.ExpiryDate,
                        UnitCost = input.UnitPrice,
                        GoodsReceipt = grn
                    };
                    
                    _context.MedicineBatches.Add(batch);
                }
            }

            po.Status = PurchaseOrderStatus.FullyReceived;
            await _context.SaveChangesAsync();

            return RedirectToPage("/Pharmacist/MasterData/Demand");
        }
    }
}
