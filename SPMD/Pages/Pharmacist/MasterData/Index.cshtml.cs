using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SPMD.Pages.Pharmacist.MasterData
{
    [Authorize(Roles = "Pharmacist,Admin,SuperAdmin")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Medicine> Medicines { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        public List<GenericName> GenericNames { get; set; } = new();
        public List<MedicineCategory> Categories { get; set; } = new();
        public List<Supplier> Suppliers { get; set; } = new();
        public List<Manufacturer> Manufacturers { get; set; } = new();

        public string ActiveTab { get; set; } = "medicines";

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        [BindProperty]
        public MedicineInputModel NewMedicine { get; set; } = new();

        [BindProperty]
        public Brand NewBrand { get; set; } = new();

        [BindProperty]
        public GenericName NewGenericName { get; set; } = new();

        [BindProperty]
        public MedicineCategory NewCategory { get; set; } = new();

        [BindProperty]
        public Supplier NewSupplier { get; set; } = new();

        [BindProperty]
        public Manufacturer NewManufacturer { get; set; } = new();

        public class MedicineInputModel
        {
            [Display(Name = "Medicine Name")]
            public string? MedicineName { get; set; }

            [Display(Name = "Brand")]
            public int? BrandId { get; set; }

            [Display(Name = "Generic Compound")]
            public int? GenericNameId { get; set; }

            [Display(Name = "Category")]
            public int? CategoryId { get; set; }

            [Display(Name = "Primary Supplier")]
            public int? SupplierId { get; set; }

            [Display(Name = "Manufacturer")]
            public int? ManufacturerId { get; set; }

            public string? Strength { get; set; } = "500mg";
            public string? DosageForm { get; set; } = "Tablet";
            public string? RouteOfAdministration { get; set; } = "Oral";
            public string? PackSize { get; set; } = "Strip of 10";
            public string? StorageConditions { get; set; } = "Room Temperature (15-25°C)";

            public string? NDC { get; set; }
            public string? UPC { get; set; }

            public bool IsPrescriptionRequired { get; set; } = true;
            public bool IsControlled { get; set; } = false;
            public string? ScheduleLevel { get; set; }
            public bool IsHazardous { get; set; } = false;
        }

        public async Task OnGetAsync(string? tab = null)
        {
            if (!string.IsNullOrWhiteSpace(tab))
            {
                ActiveTab = tab.ToLower();
            }
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Medicines = await _context.Medicines
                .Include(m => m.Brand)
                .Include(m => m.GenericName)
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .Include(m => m.Batches)
                .OrderBy(m => m.MedicineName)
                .ToListAsync();

            Brands = await _context.Brands.Include(b => b.Manufacturer).OrderBy(b => b.Name).ToListAsync();
            GenericNames = await _context.GenericNames.OrderBy(g => g.Name).ToListAsync();
            Categories = await _context.MedicineCategories.OrderBy(c => c.Name).ToListAsync();
            Suppliers = await _context.Suppliers.OrderBy(s => s.Name).ToListAsync();
            Manufacturers = await _context.Manufacturers.OrderBy(m => m.Name).ToListAsync();
        }

        public async Task<IActionResult> OnPostAddMedicineAsync()
        {
            // Auto-generate name if user left it blank
            if (string.IsNullOrWhiteSpace(NewMedicine.MedicineName))
            {
                string brandName = "";
                string genericName = "";

                if (NewMedicine.BrandId.HasValue && NewMedicine.BrandId.Value > 0)
                {
                    var brand = await _context.Brands.FindAsync(NewMedicine.BrandId.Value);
                    brandName = brand?.Name ?? "";
                }

                if (NewMedicine.GenericNameId.HasValue && NewMedicine.GenericNameId.Value > 0)
                {
                    var gen = await _context.GenericNames.FindAsync(NewMedicine.GenericNameId.Value);
                    genericName = gen?.Name ?? "";
                }

                string baseName = !string.IsNullOrEmpty(brandName) ? brandName : genericName;
                if (string.IsNullOrEmpty(baseName))
                {
                    TempData["ErrorMessage"] = "Please provide a Medicine Name or select a Brand / Generic Compound.";
                    return RedirectToPage(new { tab = "medicines" });
                }

                NewMedicine.MedicineName = $"{baseName} {NewMedicine.Strength}".Trim();
            }

            var medicine = new Medicine
            {
                MedicineName = NewMedicine.MedicineName.Trim(),
                BrandId = (NewMedicine.BrandId.HasValue && NewMedicine.BrandId.Value > 0) ? NewMedicine.BrandId : null,
                GenericNameId = (NewMedicine.GenericNameId.HasValue && NewMedicine.GenericNameId.Value > 0) ? NewMedicine.GenericNameId : null,
                CategoryId = (NewMedicine.CategoryId.HasValue && NewMedicine.CategoryId.Value > 0) ? NewMedicine.CategoryId : null,
                ManufacturerId = (NewMedicine.ManufacturerId.HasValue && NewMedicine.ManufacturerId.Value > 0) ? NewMedicine.ManufacturerId : null,
                Strength = NewMedicine.Strength?.Trim(),
                DosageForm = NewMedicine.DosageForm?.Trim(),
                RouteOfAdministration = NewMedicine.RouteOfAdministration?.Trim(),
                PackSize = NewMedicine.PackSize?.Trim(),
                StorageConditions = NewMedicine.StorageConditions?.Trim(),
                NDC = NewMedicine.NDC?.Trim(),
                UPC = NewMedicine.UPC?.Trim(),
                PricePerUnit = 0.00m,
                StockThreshold = 10,
                TargetStockLevel = 100,
                IsPrescriptionRequired = NewMedicine.IsPrescriptionRequired,
                IsControlled = NewMedicine.IsControlled,
                ScheduleLevel = NewMedicine.IsControlled ? NewMedicine.ScheduleLevel : null,
                IsHazardous = NewMedicine.IsHazardous,
                CreatedAt = DateTime.UtcNow
            };

            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Medication formulation '{medicine.MedicineName}' was successfully defined in Master Data!";
            return RedirectToPage(new { tab = "medicines" });
        }

        public async Task<IActionResult> OnPostAddBrandAsync()
        {
            if (string.IsNullOrWhiteSpace(NewBrand.Name)) return RedirectToPage(new { tab = "brands" });

            if (NewBrand.ManufacturerId.HasValue && NewBrand.ManufacturerId.Value <= 0)
            {
                NewBrand.ManufacturerId = null;
            }

            _context.Brands.Add(NewBrand);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Brand '{NewBrand.Name}' added successfully.";
            return RedirectToPage(new { tab = "brands" });
        }

        public async Task<IActionResult> OnPostAddGenericNameAsync()
        {
            if (string.IsNullOrWhiteSpace(NewGenericName.Name)) return RedirectToPage(new { tab = "generics" });

            _context.GenericNames.Add(NewGenericName);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Generic compound '{NewGenericName.Name}' added successfully.";
            return RedirectToPage(new { tab = "generics" });
        }

        public async Task<IActionResult> OnPostAddCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCategory.Name)) return RedirectToPage(new { tab = "categories" });

            _context.MedicineCategories.Add(NewCategory);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Category '{NewCategory.Name}' added successfully.";
            return RedirectToPage(new { tab = "categories" });
        }

        public async Task<IActionResult> OnPostAddSupplierAsync()
        {
            if (string.IsNullOrWhiteSpace(NewSupplier.Name)) return RedirectToPage(new { tab = "suppliers" });

            _context.Suppliers.Add(NewSupplier);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Supplier '{NewSupplier.Name}' registered successfully.";
            return RedirectToPage(new { tab = "suppliers" });
        }

        public async Task<IActionResult> OnPostAddManufacturerAsync()
        {
            if (string.IsNullOrWhiteSpace(NewManufacturer.Name)) return RedirectToPage(new { tab = "manufacturers" });

            _context.Manufacturers.Add(NewManufacturer);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Manufacturer / Lab '{NewManufacturer.Name}' registered successfully.";
            return RedirectToPage(new { tab = "manufacturers" });
        }
    }
}
