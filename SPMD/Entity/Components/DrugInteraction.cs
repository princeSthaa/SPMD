namespace SPMD.Models
{
    public class DrugInteraction : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int DrugInteractionId { get; set; }
        public string GenericNameA { get; set; } = string.Empty;
        public string GenericNameB { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public SeverityLevel Severity { get; set; } = SeverityLevel.Moderate;
    }
}

