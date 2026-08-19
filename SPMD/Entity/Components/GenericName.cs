using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class GenericName : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int GenericNameId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // e.g. Paracetamol

        public string? ScientificName { get; set; } // e.g. Acetaminophen
        
        public string? ATCCode { get; set; } // Anatomical Therapeutic Chemical code
        
        public string? PregnancyCategory { get; set; } // A, B, C, D, X
        
        public string? TherapeuticClass { get; set; } // e.g. Analgesic, Antipyretic
        
        public string? SideEffects { get; set; }
        
        public string? Contraindications { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

