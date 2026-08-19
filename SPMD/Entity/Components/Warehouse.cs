using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Warehouse : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int WarehouseId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // e.g. Main Central Warehouse, Hospital Cold Depot

        [MaxLength(20)]
        public string Code { get; set; } = string.Empty; // e.g. MCW, HCD

        [MaxLength(200)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Floor> Floors { get; set; } = new();
    }
}
