using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Rack : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int RackId { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = "Rack-01"; // e.g. Rack-A1, Rack-B2, Refrigerated Bay C-1

        [MaxLength(20)]
        public string Code { get; set; } = "RA1"; // e.g. RA1, RB2, RC1

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Shelf> Shelves { get; set; } = new();
    }
}
