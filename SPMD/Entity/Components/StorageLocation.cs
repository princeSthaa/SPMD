using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class StorageLocation : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int StorageLocationId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Warehouse { get; set; } = "Main Warehouse"; // e.g. Central Medical Store, Hospital Pharmacy Depot

        [Required]
        [MaxLength(50)]
        public string Floor { get; set; } = "Ground Floor"; // e.g. Ground Floor, 1st Floor, Basement 1

        [Required]
        [MaxLength(50)]
        public string Room { get; set; } = "Main Storage Room"; // e.g. Cold Room 101, Storage Aisle A, Narcotics Vault

        [Required]
        [MaxLength(50)]
        public string Rack { get; set; } = "Rack-01"; // e.g. Rack-A1, Rack-B2, Cold Unit C-1

        [Required]
        [MaxLength(50)]
        public string Shelf { get; set; } = "Shelf-01"; // e.g. Shelf-A, Shelf-B, Bin-03

        [MaxLength(50)]
        public string LocationCode { get; set; } = string.Empty; // Standardized: e.g. MW-G-CR101-R1-S1

        [MaxLength(50)]
        public string TemperatureClass { get; set; } = "Ambient (15-25°C)"; // e.g. Ambient, Cold Chain (2-8°C), Frozen (-20°C)

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Computed Hierarchy Display
        public string FullHierarchyPath => $"{Warehouse} ➔ {Floor} ➔ {Room} ➔ {Rack} ➔ {Shelf}";

        // Navigation
        public List<BatchStorageAllocation> Allocations { get; set; } = new();
    }
}
