using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public enum ReturnReason
    {
        DamagedInTransit,
        ExpiredOrNearExpiry,
        QualityDefect,
        IncorrectSKU,
        PackagingTampered,
        ShortShipment,
        Other
    }

    public class GoodsReceiptReturn : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int GoodsReceiptReturnId { get; set; }

        public int GoodsReceiptId { get; set; }
        public GoodsReceipt GoodsReceipt { get; set; } = null!;

        public int? PurchaseOrderItemId { get; set; }
        public PurchaseOrderItem? PurchaseOrderItem { get; set; }

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public int QuantityOrdered { get; set; }
        public int QuantityAccepted { get; set; }
        public int QuantityReturned { get; set; } // Quantity rejected/returned

        [Precision(18, 2)]
        public decimal UnitCost { get; set; }

        [Precision(18, 2)]
        public decimal TotalReturnAmount => QuantityReturned * UnitCost; // Credit claim value

        public ReturnReason Reason { get; set; } = ReturnReason.DamagedInTransit;

        [Required]
        [MaxLength(500)]
        public string ReturnRemarks { get; set; } = string.Empty; // Pharmacist explanation

        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
        public int? ReportedByUserId { get; set; }
        public User? ReportedByUser { get; set; }
    }
}
