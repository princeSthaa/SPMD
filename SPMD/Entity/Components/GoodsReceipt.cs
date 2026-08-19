using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public enum GoodsReceiptStatus
    {
        PendingVerification,
        FullyAccepted,
        PartiallyAcceptedWithReturns,
        Rejected
    }

    public class GoodsReceipt : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int GoodsReceiptId { get; set; }

        public string ReceiptNumber { get; set; } = string.Empty; // GRN-YYYYMMDD-SEQ

        public int? PurchaseOrderId { get; set; } // Nullable if received without PO
        public PurchaseOrder? PurchaseOrder { get; set; }

        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;

        // Part A: Transport & Supply Chain Documentation
        [MaxLength(100)]
        public string? SupplierInvoiceNumber { get; set; }

        public DateTime? SupplierInvoiceDate { get; set; }

        [MaxLength(100)]
        public string? DeliveryChallanNumber { get; set; } // Delivery Challan / Consignment Note / AWB #

        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        // Part D: Pharmacist Sign-Off & Disposition
        public int ReceivedByUserId { get; set; } // The Pharmacist who verified the stock
        public User ReceivedByUser { get; set; } = null!;

        [Precision(18, 2)]
        public decimal TotalInvoiceAmount { get; set; } = 0m;

        [Precision(18, 2)]
        public decimal TotalReturnedAmount { get; set; } = 0m;

        public GoodsReceiptStatus Status { get; set; } = GoodsReceiptStatus.FullyAccepted;

        public string? GeneralRemarks { get; set; }

        // Navigation
        public List<MedicineBatch> Batches { get; set; } = new();
        public List<GoodsReceiptReturn> Returns { get; set; } = new();
    }
}
