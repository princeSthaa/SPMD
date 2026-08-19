using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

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

        // Part A: Financial & Commercial Terms
        [MaxLength(50)]
        public string PaymentTerms { get; set; } = "Net 30"; // e.g. Net 30, Net 15, Advance Payment, COD, Letter of Credit

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "Bank Transfer"; // e.g. Bank Transfer, Cheque, Digital Wallet / UPI, Card, Cash

        [MaxLength(100)]
        public string? QuotationNumber { get; set; } // e.g. QT-2026-0891

        [Precision(18, 2)]
        public decimal DiscountPercentage { get; set; } = 0m;

        [Precision(18, 2)]
        public decimal TaxRate { get; set; } = 13.00m; // 13% VAT standard

        [Precision(18, 2)]
        public decimal ShippingFee { get; set; } = 0m;

        // Part B: Shipping & Logistics Strategy
        [MaxLength(100)]
        public string ShippingMethod { get; set; } = "Standard Road Freight"; // e.g. Refrigerated Cold-Chain Van, Express Air Cargo, Standard Freight, Courier

        [MaxLength(50)]
        public string StorageTemperatureClass { get; set; } = "Ambient (15-25°C)"; // e.g. Cold Chain (2-8°C), Ambient (15-25°C), Frozen (-20°C)

        [MaxLength(100)]
        public string DestinationStore { get; set; } = "Main Hospital Pharmacy Store"; // e.g. Main Hospital Pharmacy, Central Depot, Emergency Depot

        [MaxLength(50)]
        public string FreightTerms { get; set; } = "Prepaid by Supplier (DDP)"; // e.g. Prepaid by Supplier (DDP/CIF), Collect on Delivery (FOB)

        public string? ShippingTerms { get; set; }
        public string? Notes { get; set; }

        public List<PurchaseOrderItem> Items { get; set; } = new();

        // Computed Financial Properties
        public decimal SubtotalAmount => Items.Sum(i => i.QuantityOrdered * i.UnitCost);
        public decimal DiscountAmount => Math.Round(SubtotalAmount * (DiscountPercentage / 100m), 2);
        public decimal TaxableAmount => Math.Max(0m, SubtotalAmount - DiscountAmount);
        public decimal TaxAmount => Math.Round(TaxableAmount * (TaxRate / 100m), 2);
        public decimal GrandTotalAmount => TaxableAmount + TaxAmount + ShippingFee;
    }
}
