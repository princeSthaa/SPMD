using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Room : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int RoomId { get; set; }

        public int FloorId { get; set; }
        public Floor Floor { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "General Storage Room"; // e.g. Room 101 (General), Cold Room 102

        [MaxLength(20)]
        public string Code { get; set; } = "R101"; // e.g. R101, CR102, NV201

        [MaxLength(50)]
        public string TemperatureClass { get; set; } = "Ambient (15-25°C)"; // e.g. Ambient (15-25°C), Cold Chain (2-8°C), Frozen (-20°C), Controlled Vault

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Rack> Racks { get; set; } = new();
    }
}
