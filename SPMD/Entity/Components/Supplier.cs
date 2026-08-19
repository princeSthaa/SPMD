using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class Supplier : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int SupplierId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string? ContactPerson { get; set; }
        
        public string? TaxId { get; set; } // PAN/VAT
        
        public string? DrugLicenseNumber { get; set; }
        
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? AltPhone { get; set; }
        
        public string? AddressLine1 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? Country { get; set; }

        public string? PaymentTerms { get; set; } // e.g. Net 30
        public int LeadTimeDays { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

