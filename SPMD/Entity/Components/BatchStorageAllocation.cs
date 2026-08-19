using System;
using System.ComponentModel.DataAnnotations;

namespace SPMD.Models
{
    public class BatchStorageAllocation : IMustHaveTenant
    {
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public int BatchStorageAllocationId { get; set; }

        public int MedicineBatchId { get; set; }
        public MedicineBatch MedicineBatch { get; set; } = null!;

        public int ShelfId { get; set; }
        public Shelf Shelf { get; set; } = null!;

        public int? StorageLocationId { get; set; }
        public StorageLocation? StorageLocation { get; set; }

        public int Quantity { get; set; } // Quantity of units stored at this exact shelf

        public DateTime AllocatedAt { get; set; } = DateTime.UtcNow;
        public int? AllocatedByUserId { get; set; }
        public User? AllocatedByUser { get; set; }

        [MaxLength(250)]
        public string? Notes { get; set; }
    }
}
