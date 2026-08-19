namespace SPMD.Models
{
    public interface IMustHaveTenant
    {
        int TenantId { get; set; }
        Tenant? Tenant { get; set; }
    }
}
