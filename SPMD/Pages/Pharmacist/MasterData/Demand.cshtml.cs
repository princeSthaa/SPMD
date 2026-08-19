using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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
        public List<Warehouse> Warehouses { get; set; } = new();

        // Dynamic Master Data Options
        public List<ProcurementOption> PaymentTermsOptions { get; set; } = new();
        public List<ProcurementOption> PaymentMethodsOptions { get; set; } = new();
        public List<ProcurementOption> ShippingMethodsOptions { get; set; } = new();
        public List<ProcurementOption> StorageTemperatureOptions { get; set; } = new();
        public List<ProcurementOption> FreightTermsOptions { get; set; } = new();

        [BindProperty]
        public int SelectedSupplierId { get; set; }
        
        [BindProperty]
        public List<PurchaseOrderItemInput> OrderItems { get; set; } = new();

        // Part A: Financial & Commercial Terms
        [BindProperty]
        public string PaymentTerms { get; set; } = "Net 30 Days";

        [BindProperty]
        public string PaymentMethod { get; set; } = "Bank Transfer / Wire";

        [BindProperty]
        public decimal DiscountPercentage { get; set; } = 0m;

        [BindProperty]
        public decimal TaxRate { get; set; } = 13.00m;

        [BindProperty]
        public decimal ShippingFee { get; set; } = 0m;

        // Part B: Shipping & Logistics Strategy
        [BindProperty]
        public string ShippingMethod { get; set; } = "Standard Road Freight";

        [BindProperty]
        public string StorageTemperatureClass { get; set; } = "Ambient (15-25°C)";

        [BindProperty]
        public string DestinationStore { get; set; } = "Main Central Warehouse";

        [BindProperty]
        public string FreightTerms { get; set; } = "Prepaid by Supplier (DDP)";

        [BindProperty]
        public int ExpectedDeliveryDays { get; set; } = 7;

        public string MedicineMetadataJson { get; set; } = "[]";

        public class PurchaseOrderItemInput
        {
            public int MedicineId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

        public class MedicineSupplierMeta
        {
            public int MedicineId { get; set; }
            public string MedicineName { get; set; } = string.Empty;
            public string MedicineCode { get; set; } = string.Empty;
            public decimal EstimatedUnitCost { get; set; }
            public int DefaultQuantity { get; set; }
            public List<int> SupplierIds { get; set; } = new();
            public int? PrimarySupplierId { get; set; }
        }

        public async Task OnGetAsync(int? medicineId, int? quantity, bool? reorderOutOfStock)
        {
            await LoadDataAsync();

            if (reorderOutOfStock == true)
            {
                var now = DateTime.UtcNow;
                var outOfStockMeds = Medicines
                    .Where(m => m.Batches.Where(b => b.ExpiryDate > now && (b.Status == BatchStatus.Available || b.Status == BatchStatus.Allocated || b.Status == BatchStatus.Received)).Sum(b => b.QuantityAvailable) == 0)
                    .ToList();

                OrderItems.Clear();
                foreach (var m in outOfStockMeds)
                {
                    var lastBatch = m.Batches.OrderByDescending(b => b.ReceivedAt).FirstOrDefault();
                    decimal cost = (lastBatch != null && lastBatch.UnitCost > 0) ? lastBatch.UnitCost : (m.PricePerUnit > 0 ? Math.Round(m.PricePerUnit * 0.75m, 2) : 10m);

                    OrderItems.Add(new PurchaseOrderItemInput
                    {
                        MedicineId = m.MedicineId,
                        Quantity = Math.Max(m.StockThreshold * 2, 50),
                        UnitPrice = cost
                    });
                }
            }
            else if (medicineId.HasValue && medicineId.Value > 0)
            {
                var targetMed = Medicines.FirstOrDefault(m => m.MedicineId == medicineId.Value);
                if (targetMed != null)
                {
                    var lastBatch = targetMed.Batches.OrderByDescending(b => b.ReceivedAt).FirstOrDefault();
                    decimal cost = (lastBatch != null && lastBatch.UnitCost > 0) ? lastBatch.UnitCost : (targetMed.PricePerUnit > 0 ? Math.Round(targetMed.PricePerUnit * 0.75m, 2) : 10m);

                    int orderQty = quantity.HasValue && quantity.Value > 0 
                        ? quantity.Value 
                        : Math.Max(targetMed.StockThreshold * 2, 50);

                    OrderItems.Clear();
                    OrderItems.Add(new PurchaseOrderItemInput
                    {
                        MedicineId = targetMed.MedicineId,
                        Quantity = orderQty,
                        UnitPrice = cost
                    });

                    // Auto-select supplier if previous batch has supplier
                    var preferredSupplierId = targetMed.Batches.Where(b => b.SupplierId != null).OrderByDescending(b => b.ReceivedAt).Select(b => b.SupplierId).FirstOrDefault();
                    if (preferredSupplierId.HasValue)
                    {
                        SelectedSupplierId = preferredSupplierId.Value;
                    }
                }
            }

            if (!OrderItems.Any())
            {
                var firstMed = Medicines.FirstOrDefault();
                decimal firstCost = 10m;
                if (firstMed != null)
                {
                    var lb = firstMed.Batches.OrderByDescending(b => b.ReceivedAt).FirstOrDefault();
                    if (lb != null && lb.UnitCost > 0) firstCost = lb.UnitCost;
                    else if (firstMed.PricePerUnit > 0) firstCost = Math.Round(firstMed.PricePerUnit * 0.75m, 2);
                }

                OrderItems.Add(new PurchaseOrderItemInput
                {
                    MedicineId = firstMed?.MedicineId ?? 0,
                    Quantity = 100,
                    UnitPrice = firstCost
                });

                if (SelectedSupplierId == 0 && Suppliers.Any())
                {
                    SelectedSupplierId = Suppliers.First().SupplierId;
                }
            }
        }

        private async Task LoadDataAsync()
        {
            Suppliers = await _context.Suppliers.OrderBy(s => s.Name).ToListAsync();
            Medicines = await _context.Medicines
                .Include(m => m.Brand)
                .Include(m => m.GenericName)
                .Include(m => m.Batches)
                .OrderBy(m => m.MedicineName)
                .ToListAsync();

            Warehouses = await _context.Warehouses
                .Where(w => w.IsActive)
                .OrderBy(w => w.Name)
                .ToListAsync();

            // Load Dynamic Master Data Options
            var allOptions = await _context.ProcurementOptions
                .Where(o => o.IsActive)
                .OrderBy(o => o.DisplayOrder)
                .ToListAsync();

            PaymentTermsOptions = allOptions.Where(o => o.OptionType == ProcurementOptionType.PaymentTerm).ToList();
            PaymentMethodsOptions = allOptions.Where(o => o.OptionType == ProcurementOptionType.PaymentMethod).ToList();
            ShippingMethodsOptions = allOptions.Where(o => o.OptionType == ProcurementOptionType.ShippingMethod).ToList();
            StorageTemperatureOptions = allOptions.Where(o => o.OptionType == ProcurementOptionType.StorageTemperatureClass).ToList();
            FreightTermsOptions = allOptions.Where(o => o.OptionType == ProcurementOptionType.FreightTerm).ToList();

            PurchaseOrders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.CreatedByUser)
                .Include(po => po.Items)
                    .ThenInclude(poi => poi.Medicine)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();

            var metaList = Medicines.Select(m =>
            {
                var lastBatch = m.Batches.OrderByDescending(b => b.ReceivedAt).FirstOrDefault();
                decimal cost = (lastBatch != null && lastBatch.UnitCost > 0) ? lastBatch.UnitCost : (m.PricePerUnit > 0 ? Math.Round(m.PricePerUnit * 0.75m, 2) : 10m);
                var suppIds = m.Batches.Where(b => b.SupplierId != null).Select(b => b.SupplierId!.Value).Distinct().ToList();
                int? primarySuppId = m.Batches.Where(b => b.SupplierId != null).OrderByDescending(b => b.ReceivedAt).Select(b => (int?)b.SupplierId).FirstOrDefault();

                return new MedicineSupplierMeta
                {
                    MedicineId = m.MedicineId,
                    MedicineName = m.MedicineName,
                    MedicineCode = m.MedicineCode,
                    EstimatedUnitCost = cost,
                    DefaultQuantity = Math.Max(m.StockThreshold * 2, 50),
                    SupplierIds = suppIds,
                    PrimarySupplierId = primarySuppId
                };
            }).ToList();

            MedicineMetadataJson = JsonSerializer.Serialize(metaList);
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

            var deliveryDays = ExpectedDeliveryDays > 0 ? ExpectedDeliveryDays : 7;
            var po = new PurchaseOrder
            {
                SupplierId = SelectedSupplierId,
                CreatedByUserId = currentUser.UserId,
                OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                OrderDate = DateTime.UtcNow,
                ExpectedDeliveryDate = DateTime.UtcNow.AddDays(deliveryDays),
                Status = PurchaseOrderStatus.Sent,

                // Part A: Financial & Commercial Terms
                PaymentTerms = !string.IsNullOrWhiteSpace(PaymentTerms) ? PaymentTerms : "Net 30 Days",
                PaymentMethod = !string.IsNullOrWhiteSpace(PaymentMethod) ? PaymentMethod : "Bank Transfer / Wire",
                DiscountPercentage = Math.Max(0m, DiscountPercentage),
                TaxRate = Math.Max(0m, TaxRate),
                ShippingFee = Math.Max(0m, ShippingFee),

                // Part B: Shipping & Logistics Strategy
                ShippingMethod = !string.IsNullOrWhiteSpace(ShippingMethod) ? ShippingMethod : "Standard Road Freight",
                StorageTemperatureClass = !string.IsNullOrWhiteSpace(StorageTemperatureClass) ? StorageTemperatureClass : "Ambient (15-25°C)",
                DestinationStore = !string.IsNullOrWhiteSpace(DestinationStore) ? DestinationStore : "Main Central Warehouse",
                FreightTerms = !string.IsNullOrWhiteSpace(FreightTerms) ? FreightTerms : "Prepaid by Supplier (DDP)",

                Items = validItems.Select(i => new PurchaseOrderItem
                {
                    MedicineId = i.MedicineId,
                    QuantityOrdered = i.Quantity,
                    UnitCost = i.UnitPrice
                }).ToList()
            };

            _context.PurchaseOrders.Add(po);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Purchase Order #{po.OrderNumber} generated for {po.Supplier?.Name ?? "Supplier"} with Grand Total: Rs. {po.GrandTotalAmount:N2}.";
            return RedirectToPage();
        }
    }
}
