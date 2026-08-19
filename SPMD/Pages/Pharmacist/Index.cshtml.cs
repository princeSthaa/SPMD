using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using SPMD.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SPMD.Pages.Pharmacist
{
    [Authorize(Roles = "SuperAdmin,Pharmacist")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly MedicineService _medicineService;

        public IndexModel(AppDbContext context, MedicineService medicineService)
        {
            _context = context;
            _medicineService = medicineService;
        }

        public List<Medicine> LowStockMedicines { get; set; } = new();
        public List<MedicineBatch> ExpiringBatches { get; set; } = new();
        public List<Prescription> DispensingQueue { get; set; } = new();

        public async Task OnGetAsync()
        {
            LowStockMedicines = (await _medicineService.GetLowStockMedicinesAsync()).ToList();

            ExpiringBatches = await _context.MedicineBatches
                .Include(mb => mb.Medicine)
                .Where(mb => mb.Medicine != null && mb.ExpiryDate <= DateTime.UtcNow.AddDays(30) && mb.ExpiryDate > DateTime.UtcNow && mb.QuantityAvailable > 0)
                .OrderBy(mb => mb.ExpiryDate)
                .Take(5)
                .ToListAsync();

            DispensingQueue = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .Include(p => p.Items)
                    .ThenInclude(pi => pi.Medicine)
                        .ThenInclude(m => m.Batches)
                .Where(p => p.Status == PrescriptionStatus.Issued || p.Status == PrescriptionStatus.PartiallyDispensed)
                .OrderByDescending(p => p.IssuedAt)
                .ToListAsync();
        }
    }
}
