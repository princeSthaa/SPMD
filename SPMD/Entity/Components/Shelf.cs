using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Shelf : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int ShelfId { get; set; }

        public int RackId { get; set; }
        public Rack Rack { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = "Shelf-01"; // e.g. Shelf-01, Shelf-A, Bin-01

        [MaxLength(20)]
        public string Code { get; set; } = "S01"; // e.g. S01, S02, B01

        public int MaxCapacityUnits { get; set; } = 500; // Capacity limit in units

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Computed Properties
        public string LocationCode => $"{Rack?.Room?.Floor?.Warehouse?.Code ?? "WH"}-{Rack?.Room?.Floor?.Code ?? "FL"}-{Rack?.Room?.Code ?? "RM"}-{Rack?.Code ?? "RC"}-{Code}";
        public string FullHierarchyPath => $"{Rack?.Room?.Floor?.Warehouse?.Name ?? "Warehouse"} ➔ {Rack?.Room?.Floor?.Name ?? "Floor"} ➔ {Rack?.Room?.Name ?? "Room"} ➔ {Rack?.Name ?? "Rack"} ➔ {Name}";

        // Navigation
        public List<BatchStorageAllocation> Allocations { get; set; } = new();
    }
}
