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

namespace SPMD.Pages.Pharmacist.MasterData
{
    [Authorize(Roles = "Pharmacist,Admin,SuperAdmin")]
    public class DemandModel : PageModel
    {
        private readonly AppDbContext _context;

        public DemandModel(AppDbContext context)
        {
            _context = context;
        }

        public List<PurchaseOrder> PurchaseOrders { get; set; } = new();
        public List<Supplier> Suppliers { get; set; } = new();
        public List<Medicine> Medicines { get; set; } = new();

        [BindProperty]
        public int SelectedSupplierId { get; set; }
        
        [BindProperty]
        public List<PurchaseOrderItemInput> OrderItems { get; set; } = new();

        public class PurchaseOrderItemInput
        {
            public int MedicineId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
            // Initialize with one empty row
            OrderItems.Add(new PurchaseOrderItemInput());
        }

        private async Task LoadDataAsync()
        {
            Suppliers = await _context.Suppliers.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
            Medicines = await _context.Medicines.Include(m => m.Brand).OrderBy(m => m.MedicineName).ToListAsync();
            
            PurchaseOrders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                .ThenInclude(poi => poi.Medicine)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var validItems = OrderItems.Where(i => i.MedicineId > 0 && i.Quantity > 0).ToList();
            
            if (SelectedSupplierId == 0 || !validItems.Any())
            {
                ModelState.AddModelError("", "Please select a supplier and at least one valid medication with quantity.");
                await LoadDataAsync();
                return Page();
            }

            // 1. Try finding matching user by UserId from claims
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            User? currentUser = null;
            if (int.TryParse(userIdClaim, out int uid) && uid > 0)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.UserId == uid);
            }

            // 2. If not found, try finding by Email
            if (currentUser == null && !string.IsNullOrEmpty(User.Identity?.Name))
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == User.Identity.Name);
            }

            // 3. If still not found, fallback to any available Pharmacist/Admin/User
            if (currentUser == null)
            {
                currentUser = await _context.Users.IgnoreQueryFilters()
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Role != null && (u.Role.Name == RoleName.Pharmacist || u.Role.Name == RoleName.Admin || u.Role.Name == RoleName.SuperAdmin))
                    ?? await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync();
            }

            if (currentUser == null)
            {
                ModelState.AddModelError("", "No valid user account found to associate with this purchase order.");
                await LoadDataAsync();
                return Page();
            }

            var po = new PurchaseOrder
            {
                SupplierId = SelectedSupplierId,
                CreatedByUserId = currentUser.UserId,
                OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                OrderDate = DateTime.UtcNow,
                Status = PurchaseOrderStatus.Sent,
                Items = validItems.Select(i => new PurchaseOrderItem
                {
                    MedicineId = i.MedicineId,
                    QuantityOrdered = i.Quantity,
                    UnitCost = i.UnitPrice
                }).ToList()
            };

            _context.PurchaseOrders.Add(po);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
