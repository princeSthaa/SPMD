using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public enum ProcurementOptionType
    {
        PaymentTerm,
        PaymentMethod,
        ShippingMethod,
        StorageTemperatureClass,
        FreightTerm
    }

    public class ProcurementOption : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public int ProcurementOptionId { get; set; }

        [Required]
        public ProcurementOptionType OptionType { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
