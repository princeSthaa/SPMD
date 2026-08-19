using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Brand : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int BrandId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int? ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

