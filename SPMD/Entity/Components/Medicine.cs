using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace SPMD.Models
{
    public class Medicine : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int MedicineId { get; set; }
        public string MedicineCode => $"M-{MedicineId:D3}";
        public string MedicineName { get; set; } = string.Empty; // Description/SKU Name
        
        // Master Links
        public int? BrandId { get; set; }
        public Brand? Brand { get; set; }

        public int? GenericNameId { get; set; }
        public GenericName? GenericName { get; set; }

        public int? CategoryId { get; set; }
        public MedicineCategory? Category { get; set; }

        public int? ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        // Identifiers
        public string? UPC { get; set; } // Barcode
        public string? NDC { get; set; } // National Drug Code

        // Clinical Handling
        public string? Strength { get; set; } // e.g., 500mg
        public string? DosageForm { get; set; } // Tablet, Syrup
        public string? RouteOfAdministration { get; set; } // Oral, IV
        public bool IsPrescriptionRequired { get; set; } = false;
        
        // Using existing IsControlled field to map to ScheduleLevel concept, plus string for details
        public bool IsControlled { get; set; } = false;
        public string? ScheduleLevel { get; set; } // Schedule II, III, etc.
        public bool IsHazardous { get; set; } = false;

        // Inventory Rules
        public string? PackSize { get; set; } // e.g. Box of 100
        public int StockThreshold { get; set; } = 10; // Reorder Level (min)
        public int TargetStockLevel { get; set; } = 100; // Max stock
        public string? StorageConditions { get; set; } // Room Temp, Refrigerate
        public string? TaxCategory { get; set; }

        [Precision(18, 2)]
        public decimal PricePerUnit { get; set; } = 0m; // Base Selling Price

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<MedicineBatch> Batches { get; set; } = new();
        public List<PrescriptionItem> PrescriptionItems { get; set; } = new();
        public List<AllergyRecord> AllergyRecords { get; set; } = new();
    }
}

