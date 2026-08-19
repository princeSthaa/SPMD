using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public enum BatchStatus
    {
        Available = 0,    // Active available for clinical dispensing
        Allocated = 1,    // Stored on shelves & active for dispensing
        Received = 2,     // Stage 1: Received at dock, pending put-away/shelf allocation
        Quarantined = 3,
        Recalled = 4,
        Expired = 5,
        Exhausted = 6
    }

    public class MedicineBatch : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int MedicineBatchId { get; set; }
        
        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        // Procurement Links
        public int? GoodsReceiptId { get; set; }
        public GoodsReceipt? GoodsReceipt { get; set; }

        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        // Batch Tracking
        public string SystemBatchNumber { get; set; } = string.Empty; // Internal ID
        public string? ManufacturerBatchNumber { get; set; } // Printed on box

        public DateTime? ManufacturingDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Inventory Quantities
        public int InitialQuantity { get; set; }
        public int QuantityAvailable { get; set; }
        
        // Financials
        [Precision(18, 2)]
        public decimal UnitCost { get; set; } = 0m; // Landed cost

        [Precision(18, 2)]
        public decimal? SellingPrice { get; set; } // If different from base Medicine price

        // Physical
        public string? Location { get; set; } // e.g. Aisle 4, Shelf B
        public BatchStatus Status { get; set; } = BatchStatus.Available;

        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // Multi-Level Storage Allocations
        public List<BatchStorageAllocation> StorageAllocations { get; set; } = new();

        // Profit & Loss and Archive Analytics (Computed)
        public int SoldQuantity => Math.Max(0, InitialQuantity - QuantityAvailable);
        public decimal EffectiveSellingPrice => SellingPrice ?? (Medicine != null && Medicine.PricePerUnit > 0 ? Medicine.PricePerUnit : (UnitCost > 0 ? Math.Round(UnitCost * 1.25m, 2) : 0m));
        public decimal RealizedProfit => SoldQuantity * Math.Max(0m, EffectiveSellingPrice - UnitCost);
        public decimal ExpiredLoss => (Status == BatchStatus.Expired || ExpiryDate <= DateTime.UtcNow) ? (QuantityAvailable > 0 ? QuantityAvailable * UnitCost : (InitialQuantity > 0 && SoldQuantity == 0 ? InitialQuantity * UnitCost : 0m)) : 0m;
        public bool IsExpired => ExpiryDate <= DateTime.UtcNow || Status == BatchStatus.Expired;
        public bool IsSoldOut => QuantityAvailable == 0 && (Status == BatchStatus.Exhausted || !IsExpired);
        public bool IsArchived => Status == BatchStatus.Exhausted || Status == BatchStatus.Expired || Status == BatchStatus.Recalled;
    }
}

