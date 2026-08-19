using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Data.Repositories;
using SPMD.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace SPMD.Services
{
    public class MedicineService : BaseService<Medicine>
    {
        private readonly AppDbContext _context;

        public MedicineService(IRepository<Medicine> repository, AppDbContext context) : base(repository)
        {
            _context = context;
        }

        public async Task<IEnumerable<MedicineAvailabilityDto>> SearchMedicinesAsync(string searchTerm, string? dosageForm = null, List<string>? brands = null, List<string>? genericNames = null, decimal? minPrice = null, decimal? maxPrice = null, bool? isControlled = null)
        {
            var query = _context.Medicines
                .Include(m => m.Batches)
                .Include(m => m.Brand)
                .Include(m => m.GenericName)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(m => m.MedicineName.Contains(searchTerm) || 
                                       (m.Brand != null && m.Brand.Name.Contains(searchTerm)) ||
                                       (m.GenericName != null && m.GenericName.Name.Contains(searchTerm)));
            }

            if (!string.IsNullOrEmpty(dosageForm))
            {
                query = query.Where(m => m.DosageForm == dosageForm);
            }

            if (brands != null && brands.Any())
            {
                query = query.Where(m => m.Brand != null && brands.Contains(m.Brand.Name));
            }

            if (genericNames != null && genericNames.Any())
            {
                query = query.Where(m => m.GenericName != null && genericNames.Contains(m.GenericName.Name));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(m => m.PricePerUnit >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(m => m.PricePerUnit <= maxPrice.Value);
            }

            if (isControlled.HasValue)
            {
                query = query.Where(m => m.IsControlled == isControlled.Value);
            }

            var medicines = await query.ToListAsync();

            return medicines.Select(m =>
            {
                // Filter out expired batches and sum quantities
                var totalQuantity = m.Batches
                    .Where(b => b.ExpiryDate > DateTime.UtcNow)
                    .Sum(b => b.QuantityAvailable);

                string status = "Out of Stock";
                if (totalQuantity > m.StockThreshold)
                {
                    status = "In Stock";
                }
                else if (totalQuantity > 0)
                {
                    status = "Limited Stock";
                }

                return new MedicineAvailabilityDto
                {
                    MedicineId = m.MedicineId,
                    MedicineName = m.MedicineName,
                    Brand = m.Brand?.Name,
                    GenericName = m.GenericName?.Name ?? string.Empty,
                    TotalQuantity = totalQuantity,
                    AvailabilityStatus = status,
                    PricePerUnit = m.PricePerUnit
                };
            });
        }

        public async Task<IEnumerable<Medicine>> GetLowStockMedicinesAsync()
        {
            return await _context.Medicines
                .Include(m => m.Batches)
                .Where(m => m.Batches.Where(b => b.ExpiryDate > DateTime.UtcNow).Sum(b => b.QuantityAvailable) <= m.StockThreshold)
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicineBatch>> GetBatchesForMedicineAsync(int medicineId)
        {
            return await _context.MedicineBatches
                .Where(mb => mb.MedicineId == medicineId && mb.QuantityAvailable > 0)
                .OrderBy(mb => mb.ExpiryDate) // FEFO: First Expired First Out
                .ToListAsync();
        }
        
        public async Task<List<string>> GetAllBrandsAsync()
        {
            return await _context.Brands
                .Select(b => b.Name)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();
        }

        public async Task<List<string>> GetAllGenericNamesAsync()
        {
            return await _context.GenericNames
                .Select(g => g.Name)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();
        }
    }
}
