using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class PurchaseOrderItem : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int PurchaseOrderItemId { get; set; }

        public int PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; } = null!;

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public int QuantityOrdered { get; set; }
        public int QuantityReceived { get; set; } = 0;

        [Precision(18, 2)]
        public decimal UnitCost { get; set; } = 0m;
        
        [Precision(18, 2)]
        public decimal TotalCost { get; set; } = 0m; // Often calculated, but good to store for snapshot
    }
}

