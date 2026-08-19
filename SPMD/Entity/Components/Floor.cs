using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Floor : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int FloorId { get; set; }

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = "Ground Floor"; // e.g. Ground Floor, 1st Floor, Basement 1

        [MaxLength(20)]
        public string Code { get; set; } = "GF"; // e.g. GF, 1F, B1

        public int FloorNumber { get; set; } = 0;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Room> Rooms { get; set; } = new();
    }
}
