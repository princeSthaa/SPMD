using Microsoft.EntityFrameworkCore;
using SPMD.Models;
using SPMD.Services;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SPMD.Data;

public class AppDbContext : DbContext
{
  private readonly ITenantProvider _tenantProvider;
  public int? CurrentTenantId => _tenantProvider?.GetTenantId();

  public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider) : base(options) 
  { 
      _tenantProvider = tenantProvider;
  }

  // Parameterless constructor for EF Core tooling/migrations if needed
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
  { 
      _tenantProvider = null!;
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Prescription -> Patient (prevent cascade)
    modelBuilder.Entity<Prescription>()
        .HasOne(p => p.Patient)
        .WithMany(pt => pt.Prescriptions)
        .HasForeignKey(p => p.PatientId)
        .OnDelete(DeleteBehavior.Restrict);

    // Prescription -> Doctor (prevent cascade)
    modelBuilder.Entity<Prescription>()
        .HasOne(p => p.Doctor)
        .WithMany(d => d.Prescriptions)
        .HasForeignKey(p => p.DoctorId)
        .OnDelete(DeleteBehavior.Restrict);

    // PrescriptionItem -> Prescription (prevent cascade)
    modelBuilder.Entity<PrescriptionItem>()
        .HasOne(pi => pi.Prescription)
        .WithMany(p => p.Items)
        .HasForeignKey(pi => pi.PrescriptionId)
        .OnDelete(DeleteBehavior.Restrict);

    // DispensingRecord -> PrescriptionItem (prevent cascade)
    modelBuilder.Entity<DispensingRecord>()
        .HasOne(dr => dr.PrescriptionItem)
        .WithMany(pi => pi.DispensingRecords)
        .HasForeignKey(dr => dr.PrescriptionItemId)
        .OnDelete(DeleteBehavior.Restrict);

    // DispensingRecord -> Patient (prevent cascade)
    modelBuilder.Entity<DispensingRecord>()
        .HasOne(dr => dr.Patient)
        .WithMany(p => p.DispensingRecords)
        .HasForeignKey(dr => dr.PatientId)
        .OnDelete(DeleteBehavior.Restrict);

    // DispensingRecord -> Pharmacist (optional)
    modelBuilder.Entity<DispensingRecord>()
        .HasOne(dr => dr.Pharmacist)
        .WithMany(ph => ph.DispensingRecords)
        .HasForeignKey(dr => dr.PharmacistId)
        .OnDelete(DeleteBehavior.Restrict);

    // DispensingRecord -> User (audit trail)
    modelBuilder.Entity<DispensingRecord>()
        .HasOne(dr => dr.DispensedByUser)
        .WithMany()
        .HasForeignKey(dr => dr.DispensedByUserId)
        .OnDelete(DeleteBehavior.Restrict);

    // DispensingRecord -> Doctor (optional)
    modelBuilder.Entity<DispensingRecord>()
        .HasOne(dr => dr.Doctor)
        .WithMany(d => d.DispensingRecords)
        .HasForeignKey(dr => dr.DoctorId)
        .OnDelete(DeleteBehavior.Restrict);

    // MedicineBatch -> Medicine (prevent cascade)
    modelBuilder.Entity<MedicineBatch>()
        .HasOne(mb => mb.Medicine)
        .WithMany(m => m.Batches)
        .HasForeignKey(mb => mb.MedicineId)
        .OnDelete(DeleteBehavior.Restrict);

    // NEW RELATIONS FOR ENTERPRISE SCHEMA
    modelBuilder.Entity<PurchaseOrder>()
        .HasOne(po => po.Supplier)
        .WithMany()
        .HasForeignKey(po => po.SupplierId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<PurchaseOrder>()
        .HasOne(po => po.CreatedByUser)
        .WithMany()
        .HasForeignKey(po => po.CreatedByUserId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<PurchaseOrderItem>()
        .HasOne(poi => poi.PurchaseOrder)
        .WithMany(po => po.Items)
        .HasForeignKey(poi => poi.PurchaseOrderId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<PurchaseOrderItem>()
        .HasOne(poi => poi.Medicine)
        .WithMany()
        .HasForeignKey(poi => poi.MedicineId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<GoodsReceipt>()
        .HasOne(gr => gr.Supplier)
        .WithMany()
        .HasForeignKey(gr => gr.SupplierId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<GoodsReceipt>()
        .HasOne(gr => gr.ReceivedByUser)
        .WithMany()
        .HasForeignKey(gr => gr.ReceivedByUserId)
        .OnDelete(DeleteBehavior.Restrict);
        
    modelBuilder.Entity<MedicineBatch>()
        .HasOne(mb => mb.GoodsReceipt)
        .WithMany(gr => gr.Batches)
        .HasForeignKey(mb => mb.GoodsReceiptId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<MedicineBatch>()
        .HasOne(mb => mb.Supplier)
        .WithMany()
        .HasForeignKey(mb => mb.SupplierId)
        .OnDelete(DeleteBehavior.Restrict);


    // Align table names with existing migrations (singular)
    modelBuilder.Entity<User>().ToTable("User");
    modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

    modelBuilder.Entity<Role>().ToTable("Role");
    modelBuilder.Entity<Patient>().ToTable("Patient");
    modelBuilder.Entity<Medicine>().ToTable("Medicine");
    modelBuilder.Entity<AllergyRecord>().ToTable("AllergyRecord");
    modelBuilder.Entity<AuditLog>().ToTable("AuditLog");
    modelBuilder.Entity<DispensingRecord>().ToTable("DispensingRecord");
    modelBuilder.Entity<Pharmacist>().ToTable("Pharmacist");
    modelBuilder.Entity<Prescription>().ToTable("Prescription");
    modelBuilder.Entity<PrescriptionItem>().ToTable("PrescriptionItem");
    modelBuilder.Entity<MedicineBatch>().ToTable("MedicineBatch");
    modelBuilder.Entity<Doctor>().ToTable("Doctors"); // Keep as is from InitialCreate
    modelBuilder.Entity<Manufacturer>().ToTable("Manufacturer");

    // New Tables
    modelBuilder.Entity<GenericName>().ToTable("GenericName");
    modelBuilder.Entity<MedicineCategory>().ToTable("MedicineCategory");
    modelBuilder.Entity<Brand>().ToTable("Brand");
    modelBuilder.Entity<Supplier>().ToTable("Supplier");
    modelBuilder.Entity<PurchaseOrder>().ToTable("PurchaseOrder");
    modelBuilder.Entity<PurchaseOrderItem>().ToTable("PurchaseOrderItem");
    modelBuilder.Entity<GoodsReceipt>().ToTable("GoodsReceipt");
    modelBuilder.Entity<GoodsReceiptReturn>().ToTable("GoodsReceiptReturn");
    modelBuilder.Entity<StorageLocation>().ToTable("StorageLocation");
    modelBuilder.Entity<BatchStorageAllocation>().ToTable("BatchStorageAllocation");
    modelBuilder.Entity<Warehouse>().ToTable("Warehouse");
    modelBuilder.Entity<Floor>().ToTable("Floor");
    modelBuilder.Entity<Room>().ToTable("Room");
    modelBuilder.Entity<Rack>().ToTable("Rack");
    modelBuilder.Entity<Shelf>().ToTable("Shelf");

    // Apply Global Query Filters for IMustHaveTenant
    modelBuilder.Entity<User>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Patient>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Medicine>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<AllergyRecord>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<AuditLog>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<DispensingRecord>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Pharmacist>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Prescription>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<PrescriptionItem>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<MedicineBatch>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Doctor>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Manufacturer>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<GenericName>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<MedicineCategory>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Brand>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Supplier>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<PurchaseOrder>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<PurchaseOrderItem>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<GoodsReceipt>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<GoodsReceiptReturn>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<StorageLocation>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<BatchStorageAllocation>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Warehouse>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Floor>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Room>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Rack>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<Shelf>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<MedicineRequest>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    modelBuilder.Entity<DrugInteraction>().HasQueryFilter(e => e.TenantId == CurrentTenantId);

    // Prevent Cascade Delete on Tenant relationships to avoid SQL Server cycles
    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
        if (typeof(IMustHaveTenant).IsAssignableFrom(entityType.ClrType))
        {
            modelBuilder.Entity(entityType.ClrType)
                .HasOne(typeof(Tenant), "Tenant")
                .WithMany()
                .HasForeignKey("TenantId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
  }

  public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
      ApplyTenantId();
      return base.SaveChangesAsync(cancellationToken);
  }

  public override int SaveChanges()
  {
      ApplyTenantId();
      return base.SaveChanges();
  }

  private void ApplyTenantId()
  {
      int resolvedTenantId = (CurrentTenantId.HasValue && CurrentTenantId.Value > 0)
          ? CurrentTenantId.Value
          : 1;

      foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>().Where(e => e.State == EntityState.Added))
      {
          if (entry.Entity.TenantId <= 0)
          {
              entry.Entity.TenantId = resolvedTenantId;
          }
      }
  }

  public DbSet<Doctor> Doctors { get; set; } = null!;
  public DbSet<User> Users { get; set; } = null!;
  public DbSet<Patient> Patients { get; set; } = null!;
  public DbSet<Prescription> Prescriptions { get; set; } = null!;
  public DbSet<PrescriptionItem> PrescriptionItems { get; set; } = null!;
  public DbSet<Medicine> Medicines { get; set; } = null!;
  public DbSet<DispensingRecord> DispensingRecords { get; set; } = null!;
  public DbSet<AllergyRecord> AllergyRecords { get; set; } = null!;
  public DbSet<Role> Roles { get; set; } = null!;
  public DbSet<Pharmacist> Pharmacists { get; set; } = null!;
  public DbSet<AuditLog> AuditLogs { get; set; } = null!;
  public DbSet<MedicineBatch> MedicineBatches { get; set; } = null!;
  public DbSet<MedicineRequest> MedicineRequests { get; set; } = null!;
  public DbSet<DrugInteraction> DrugInteractions { get; set; } = null!;
  public DbSet<Manufacturer> Manufacturers { get; set; } = null!;

  // New DbSets
  public DbSet<GenericName> GenericNames { get; set; } = null!;
  public DbSet<MedicineCategory> MedicineCategories { get; set; } = null!;
  public DbSet<Brand> Brands { get; set; } = null!;
  public DbSet<Supplier> Suppliers { get; set; } = null!;
  public DbSet<PurchaseOrder> PurchaseOrders { get; set; } = null!;
  public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; } = null!;
  public DbSet<GoodsReceipt> GoodsReceipts { get; set; } = null!;
  public DbSet<GoodsReceiptReturn> GoodsReceiptReturns { get; set; } = null!;
  public DbSet<StorageLocation> StorageLocations { get; set; } = null!;
  public DbSet<BatchStorageAllocation> BatchStorageAllocations { get; set; } = null!;
  public DbSet<Warehouse> Warehouses { get; set; } = null!;
  public DbSet<Floor> Floors { get; set; } = null!;
  public DbSet<Room> Rooms { get; set; } = null!;
  public DbSet<Rack> Racks { get; set; } = null!;
  public DbSet<Shelf> Shelves { get; set; } = null!;
  public DbSet<ProcurementOption> ProcurementOptions { get; set; } = null!;
  public DbSet<Tenant> Tenants { get; set; } = null!;
}
