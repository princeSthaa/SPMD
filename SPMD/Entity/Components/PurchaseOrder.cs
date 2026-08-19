using System;
using System.Collections.Generic;

namespace SPMD.Models
{
    public enum PurchaseOrderStatus
    {
        Draft,
        Approved,
        Sent,
        PartiallyReceived,
        FullyReceived,
        ClosedShort,
        Cancelled
    }

    public class PurchaseOrder : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int PurchaseOrderId { get; set; }
        
        public string OrderNumber { get; set; } = string.Empty; // e.g. PO-YYYYMMDD-SEQ

        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;

        public int CreatedByUserId { get; set; } // The Pharmacist who created it
        public User CreatedByUser { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpectedDeliveryDate { get; set; }

        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;

        public string? ShippingTerms { get; set; }
        public string? Notes { get; set; }

        public List<PurchaseOrderItem> Items { get; set; } = new();
    }
}

