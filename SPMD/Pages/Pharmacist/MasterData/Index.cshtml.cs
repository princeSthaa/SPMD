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
        public List<ProcurementOption> ProcurementOptions { get; set; } = new();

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

        [BindProperty]
        public ProcurementOption NewProcurementOption { get; set; } = new();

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

            [Display(Name = "Manufacturer / Lab")]
            public int? ManufacturerId { get; set; }

            public string? Strength { get; set; }
            public string? DosageForm { get; set; }
            public string? RouteOfAdministration { get; set; }
            public string? PackSize { get; set; }
            public string? StorageConditions { get; set; }
            public string? NDC { get; set; }
            public string? UPC { get; set; }

            public bool IsPrescriptionRequired { get; set; }
            public bool IsControlled { get; set; }
            public string? ScheduleLevel { get; set; }
            public bool IsHazardous { get; set; }
        }

        public async Task OnGetAsync(string? tab)
        {
            if (!string.IsNullOrEmpty(tab))
            {
                ActiveTab = tab.ToLower();
            }

            Medicines = await _context.Medicines
                .Include(m => m.Brand)
                .Include(m => m.GenericName)
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .Include(m => m.Batches)
                .OrderBy(m => m.MedicineName)
                .ToListAsync();

            Brands = await _context.Brands
                .Include(b => b.Manufacturer)
                .OrderBy(b => b.Name)
                .ToListAsync();

            GenericNames = await _context.GenericNames
                .OrderBy(g => g.Name)
                .ToListAsync();

            Categories = await _context.MedicineCategories
                .OrderBy(c => c.Name)
                .ToListAsync();

            Suppliers = await _context.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();

            Manufacturers = await _context.Manufacturers
                .OrderBy(m => m.Name)
                .ToListAsync();

            ProcurementOptions = await _context.ProcurementOptions
                .OrderBy(o => o.OptionType)
                .ThenBy(o => o.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddMedicineAsync()
        {
            if (string.IsNullOrWhiteSpace(NewMedicine.MedicineName))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Medication name is required." });
                TempData["ErrorMessage"] = "Medication name is required.";
                return RedirectToPage(new { tab = "medicines" });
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

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var brand = medicine.BrandId.HasValue ? await _context.Brands.FindAsync(medicine.BrandId) : null;
                var generic = medicine.GenericNameId.HasValue ? await _context.GenericNames.FindAsync(medicine.GenericNameId) : null;
                var cat = medicine.CategoryId.HasValue ? await _context.MedicineCategories.FindAsync(medicine.CategoryId) : null;
                var mfg = medicine.ManufacturerId.HasValue ? await _context.Manufacturers.FindAsync(medicine.ManufacturerId) : null;
                var totalCount = await _context.Medicines.CountAsync();

                return new JsonResult(new
                {
                    success = true,
                    message = $"Medication formulation '{medicine.MedicineName}' was successfully defined in Master Data!",
                    tab = "medicines",
                    tabCount = totalCount,
                    data = new
                    {
                        id = medicine.MedicineId,
                        name = medicine.MedicineName,
                        strength = medicine.Strength ?? "-",
                        dosageForm = medicine.DosageForm ?? "-",
                        brandName = brand?.Name ?? "-",
                        genericName = generic?.Name ?? "-",
                        categoryName = cat?.Name ?? "-",
                        manufacturerName = mfg?.Name ?? "-",
                        isPrescription = medicine.IsPrescriptionRequired,
                        isControlled = medicine.IsControlled,
                        isHazardous = medicine.IsHazardous,
                        stock = 0
                    }
                });
            }

            TempData["SuccessMessage"] = $"Medication formulation '{medicine.MedicineName}' was successfully defined in Master Data!";
            return RedirectToPage(new { tab = "medicines" });
        }

        public async Task<IActionResult> OnPostAddBrandAsync()
        {
            if (string.IsNullOrWhiteSpace(NewBrand.Name))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Brand name is required." });
                return RedirectToPage(new { tab = "brands" });
            }

            if (NewBrand.ManufacturerId.HasValue && NewBrand.ManufacturerId.Value <= 0)
            {
                NewBrand.ManufacturerId = null;
            }

            _context.Brands.Add(NewBrand);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var mfg = NewBrand.ManufacturerId.HasValue ? await _context.Manufacturers.FindAsync(NewBrand.ManufacturerId) : null;
                var totalCount = await _context.Brands.CountAsync();
                return new JsonResult(new
                {
                    success = true,
                    message = $"Brand '{NewBrand.Name}' added successfully.",
                    tab = "brands",
                    tabCount = totalCount,
                    data = new
                    {
                        id = NewBrand.BrandId,
                        name = NewBrand.Name,
                        manufacturerName = mfg?.Name ?? "None / Generic",
                        mfgId = NewBrand.ManufacturerId,
                        medicinesCount = 0
                    }
                });
            }

            TempData["SuccessMessage"] = $"Brand '{NewBrand.Name}' added successfully.";
            return RedirectToPage(new { tab = "brands" });
        }

        public async Task<IActionResult> OnPostAddGenericNameAsync()
        {
            if (string.IsNullOrWhiteSpace(NewGenericName.Name))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Generic compound name is required." });
                return RedirectToPage(new { tab = "generics" });
            }

            _context.GenericNames.Add(NewGenericName);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var totalCount = await _context.GenericNames.CountAsync();
                return new JsonResult(new
                {
                    success = true,
                    message = $"Generic compound '{NewGenericName.Name}' added successfully.",
                    tab = "generics",
                    tabCount = totalCount,
                    data = new
                    {
                        id = NewGenericName.GenericNameId,
                        name = NewGenericName.Name,
                        scientificName = NewGenericName.ScientificName ?? "-",
                        theraClass = NewGenericName.TherapeuticClass ?? "-",
                        atcCode = NewGenericName.ATCCode ?? "-",
                        medicinesCount = 0
                    }
                });
            }

            TempData["SuccessMessage"] = $"Generic compound '{NewGenericName.Name}' added successfully.";
            return RedirectToPage(new { tab = "generics" });
        }

        public async Task<IActionResult> OnPostAddCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCategory.Name))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Category name is required." });
                return RedirectToPage(new { tab = "categories" });
            }

            _context.MedicineCategories.Add(NewCategory);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var totalCount = await _context.MedicineCategories.CountAsync();
                return new JsonResult(new
                {
                    success = true,
                    message = $"Therapeutic Category '{NewCategory.Name}' added successfully.",
                    tab = "categories",
                    tabCount = totalCount,
                    data = new
                    {
                        id = NewCategory.CategoryId,
                        name = NewCategory.Name,
                        description = NewCategory.Description ?? "-",
                        medicinesCount = 0
                    }
                });
            }

            TempData["SuccessMessage"] = $"Category '{NewCategory.Name}' added successfully.";
            return RedirectToPage(new { tab = "categories" });
        }

        public async Task<IActionResult> OnPostAddSupplierAsync()
        {
            if (string.IsNullOrWhiteSpace(NewSupplier.Name))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Supplier name is required." });
                return RedirectToPage(new { tab = "suppliers" });
            }

            _context.Suppliers.Add(NewSupplier);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var totalCount = await _context.Suppliers.CountAsync();
                return new JsonResult(new
                {
                    success = true,
                    message = $"Supplier '{NewSupplier.Name}' registered successfully.",
                    tab = "suppliers",
                    tabCount = totalCount,
                    data = new
                    {
                        id = NewSupplier.SupplierId,
                        name = NewSupplier.Name,
                        taxId = NewSupplier.TaxId ?? "-",
                        license = NewSupplier.DrugLicenseNumber ?? "-",
                        email = NewSupplier.ContactEmail ?? "",
                        phone = NewSupplier.ContactPhone ?? "",
                        isActive = NewSupplier.IsActive
                    }
                });
            }

            TempData["SuccessMessage"] = $"Supplier '{NewSupplier.Name}' registered successfully.";
            return RedirectToPage(new { tab = "suppliers" });
        }

        public async Task<IActionResult> OnPostAddManufacturerAsync()
        {
            if (string.IsNullOrWhiteSpace(NewManufacturer.Name))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Manufacturer name is required." });
                return RedirectToPage(new { tab = "manufacturers" });
            }

            _context.Manufacturers.Add(NewManufacturer);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var totalCount = await _context.Manufacturers.CountAsync();
                return new JsonResult(new
                {
                    success = true,
                    message = $"Manufacturer / Lab '{NewManufacturer.Name}' registered successfully.",
                    tab = "manufacturers",
                    tabCount = totalCount,
                    data = new
                    {
                        id = NewManufacturer.ManufacturerId,
                        name = NewManufacturer.Name,
                        country = NewManufacturer.Address ?? "-",
                        license = NewManufacturer.LicenseNumber ?? "-",
                        email = NewManufacturer.ContactEmail ?? "-",
                        brandsCount = 0
                    }
                });
            }

            TempData["SuccessMessage"] = $"Manufacturer / Lab '{NewManufacturer.Name}' registered successfully.";
            return RedirectToPage(new { tab = "manufacturers" });
        }

        public async Task<IActionResult> OnPostAddProcurementOptionAsync()
        {
            if (string.IsNullOrWhiteSpace(NewProcurementOption.Name))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, message = "Option Name is required." });
                TempData["ErrorMessage"] = "Option Name is required.";
                return RedirectToPage(new { tab = "terms" });
            }

            NewProcurementOption.Name = NewProcurementOption.Name.Trim();
            NewProcurementOption.Description = NewProcurementOption.Description?.Trim();
            NewProcurementOption.CreatedAt = DateTime.UtcNow;
            NewProcurementOption.IsActive = true;

            if (NewProcurementOption.DisplayOrder <= 0)
            {
                var maxOrder = await _context.ProcurementOptions
                    .Where(o => o.OptionType == NewProcurementOption.OptionType)
                    .MaxAsync(o => (int?)o.DisplayOrder) ?? 0;
                NewProcurementOption.DisplayOrder = maxOrder + 1;
            }

            _context.ProcurementOptions.Add(NewProcurementOption);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var totalCount = await _context.ProcurementOptions.CountAsync();
                var catCount = await _context.ProcurementOptions.CountAsync(o => o.OptionType == NewProcurementOption.OptionType);
                return new JsonResult(new
                {
                    success = true,
                    message = $"Dynamic Term '{NewProcurementOption.Name}' added as Position #{NewProcurementOption.DisplayOrder} under {NewProcurementOption.OptionType}!",
                    tab = "terms",
                    tabCount = totalCount,
                    catCount = catCount,
                    data = new
                    {
                        id = NewProcurementOption.ProcurementOptionId,
                        name = NewProcurementOption.Name,
                        description = NewProcurementOption.Description ?? "-",
                        order = NewProcurementOption.DisplayOrder,
                        cat = NewProcurementOption.OptionType.ToString(),
                        isActive = NewProcurementOption.IsActive
                    }
                });
            }

            TempData["SuccessMessage"] = $"Dynamic Term '{NewProcurementOption.Name}' added as Position #{NewProcurementOption.DisplayOrder} under {NewProcurementOption.OptionType}!";
            return RedirectToPage(new { tab = "terms" });
        }

        public async Task<IActionResult> OnPostMoveProcurementOptionAsync(int optionId, string direction)
        {
            var current = await _context.ProcurementOptions.FindAsync(optionId);
            if (current == null) return RedirectToPage(new { tab = "terms" });

            var categoryItems = await _context.ProcurementOptions
                .Where(o => o.OptionType == current.OptionType)
                .OrderBy(o => o.DisplayOrder)
                .ThenBy(o => o.ProcurementOptionId)
                .ToListAsync();

            int currentIndex = categoryItems.FindIndex(o => o.ProcurementOptionId == optionId);
            if (currentIndex < 0) return RedirectToPage(new { tab = "terms" });

            if (direction == "up" && currentIndex > 0)
            {
                var prev = categoryItems[currentIndex - 1];
                int temp = current.DisplayOrder;
                current.DisplayOrder = prev.DisplayOrder;
                prev.DisplayOrder = temp;

                // Ensure strict inequality if they were identical
                if (current.DisplayOrder == prev.DisplayOrder)
                {
                    prev.DisplayOrder = Math.Max(1, current.DisplayOrder + 1);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Moved '{current.Name}' up to Position #{current.DisplayOrder}.";
            }
            else if (direction == "down" && currentIndex < categoryItems.Count - 1)
            {
                var next = categoryItems[currentIndex + 1];
                int temp = current.DisplayOrder;
                current.DisplayOrder = next.DisplayOrder;
                next.DisplayOrder = temp;

                // Ensure strict inequality if they were identical
                if (current.DisplayOrder == next.DisplayOrder)
                {
                    next.DisplayOrder = current.DisplayOrder + 1;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Moved '{current.Name}' down to Position #{current.DisplayOrder}.";
            }

            return RedirectToPage(new { tab = "terms" });
        }

        public class UpdateOrderPositionInput
        {
            public int OptionId { get; set; }
            public int NewPosition { get; set; }
        }

        public async Task<IActionResult> OnPostUpdateOrderPositionAsync([FromBody] UpdateOrderPositionInput input)
        {
            if (input == null || input.OptionId <= 0)
            {
                return new JsonResult(new { success = false, message = "Invalid term ID." });
            }

            var targetItem = await _context.ProcurementOptions.FindAsync(input.OptionId);
            if (targetItem == null)
            {
                return new JsonResult(new { success = false, message = "Term not found." });
            }

            // Load all items in the same category ordered by existing DisplayOrder
            var categoryItems = await _context.ProcurementOptions
                .Where(o => o.OptionType == targetItem.OptionType)
                .OrderBy(o => o.DisplayOrder)
                .ThenBy(o => o.ProcurementOptionId)
                .ToListAsync();

            int totalCount = categoryItems.Count;
            int targetPos = Math.Clamp(input.NewPosition, 1, totalCount);

            // Remove targetItem from list and reinsert at targetPos - 1
            categoryItems.RemoveAll(o => o.ProcurementOptionId == targetItem.ProcurementOptionId);
            categoryItems.Insert(targetPos - 1, targetItem);

            // Normalize dense 1..N order
            for (int i = 0; i < categoryItems.Count; i++)
            {
                categoryItems[i].DisplayOrder = i + 1;
            }

            await _context.SaveChangesAsync();

            var updated = categoryItems.Select(o => new {
                id = o.ProcurementOptionId,
                order = o.DisplayOrder,
                name = o.Name,
                cat = o.OptionType.ToString()
            }).ToList();

            return new JsonResult(new {
                success = true,
                message = $"Moved '{targetItem.Name}' to Position #{targetItem.DisplayOrder} ({targetItem.OptionType}).",
                updatedItems = updated
            });
        }

        public async Task<IActionResult> OnPostToggleProcurementOptionAsync(int optionId)
        {
            var opt = await _context.ProcurementOptions.FindAsync(optionId);
            if (opt != null)
            {
                opt.IsActive = !opt.IsActive;
                await _context.SaveChangesAsync();
                
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return new JsonResult(new { success = true, isActive = opt.IsActive, message = $"Term '{opt.Name}' status set to {(opt.IsActive ? "Active" : "Inactive")}." });
                }

                TempData["SuccessMessage"] = $"Term '{opt.Name}' status updated to {(opt.IsActive ? "Active" : "Inactive")}.";
            }
            return RedirectToPage(new { tab = "terms" });
        }

        public async Task<IActionResult> OnPostDeleteProcurementOptionAsync(int optionId)
        {
            var opt = await _context.ProcurementOptions.FindAsync(optionId);
            if (opt != null)
            {
                _context.ProcurementOptions.Remove(opt);
                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return new JsonResult(new { success = true, message = $"Term '{opt.Name}' deleted." });
                }

                TempData["SuccessMessage"] = $"Term '{opt.Name}' deleted.";
            }
            return RedirectToPage(new { tab = "terms" });
        }

        public async Task<IActionResult> OnPostDeleteBrandAsync(int id)
        {
            var item = await _context.Brands.FindAsync(id);
            if (item != null)
            {
                _context.Brands.Remove(item);
                await _context.SaveChangesAsync();
                var count = await _context.Brands.CountAsync();
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return new JsonResult(new { success = true, tab = "brands", tabCount = count, message = $"Brand '{item.Name}' deleted." });
                }
                TempData["SuccessMessage"] = $"Brand '{item.Name}' deleted.";
            }
            return RedirectToPage(new { tab = "definitions" });
        }

        public async Task<IActionResult> OnPostDeleteGenericAsync(int id)
        {
            var item = await _context.GenericNames.FindAsync(id);
            if (item != null)
            {
                _context.GenericNames.Remove(item);
                await _context.SaveChangesAsync();
                var count = await _context.GenericNames.CountAsync();
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return new JsonResult(new { success = true, tab = "generics", tabCount = count, message = $"Generic '{item.Name}' deleted." });
                }
                TempData["SuccessMessage"] = $"Generic '{item.Name}' deleted.";
            }
            return RedirectToPage(new { tab = "definitions" });
        }

        public async Task<IActionResult> OnPostDeleteCategoryAsync(int id)
        {
            var item = await _context.MedicineCategories.FindAsync(id);
            if (item != null)
            {
                _context.MedicineCategories.Remove(item);
                await _context.SaveChangesAsync();
                var count = await _context.MedicineCategories.CountAsync();
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return new JsonResult(new { success = true, tab = "categories", tabCount = count, message = $"Category '{item.Name}' deleted." });
                }
                TempData["SuccessMessage"] = $"Category '{item.Name}' deleted.";
            }
            return RedirectToPage(new { tab = "definitions" });
        }

        public async Task<IActionResult> OnPostDeleteManufacturerAsync(int id)
        {
            var item = await _context.Manufacturers.FindAsync(id);
            if (item != null)
            {
                _context.Manufacturers.Remove(item);
                await _context.SaveChangesAsync();
                var count = await _context.Manufacturers.CountAsync();
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return new JsonResult(new { success = true, tab = "manufacturers", tabCount = count, message = $"Manufacturer '{item.Name}' deleted." });
                }
                TempData["SuccessMessage"] = $"Manufacturer '{item.Name}' deleted.";
            }
            return RedirectToPage(new { tab = "definitions" });
        }
    }
}
