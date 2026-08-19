using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public enum BatchStatus
    {
        Quarantined,
        Available,
        Recalled,
        Expired,
        Exhausted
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
    }
}

