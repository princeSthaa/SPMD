using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SPMD.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Database.IsRelational())
            {
                context.Database.Migrate();
            }

            // 0. Seed Default Tenant
            int defaultTenantId = 1;
            var defaultTenant = context.Tenants.IgnoreQueryFilters().FirstOrDefault(t => t.TenantId == 1)
                ?? context.Tenants.IgnoreQueryFilters().FirstOrDefault();

            if (defaultTenant == null)
            {
                defaultTenant = new Tenant { Name = "PMD Default Hospital", ContactEmail = "admin@pmd.org", CreatedAt = DateTime.UtcNow, IsActive = true };
                context.Tenants.Add(defaultTenant);
                context.SaveChanges();
            }
            defaultTenantId = defaultTenant.TenantId;

            // Fix any legacy rows where TenantId = 0 (from multi-tenancy migration default value)
            if (context.Database.IsRelational())
            {
                context.Database.ExecuteSql($@"
                    UPDATE [User] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Doctors] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Pharmacist] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Patient] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Medicine] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [MedicineBatch] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Brand] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [GenericName] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [MedicineCategory] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Manufacturer] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Supplier] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [PurchaseOrder] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [PurchaseOrderItem] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [GoodsReceipt] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [Prescription] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [PrescriptionItem] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [DispensingRecord] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [AuditLog] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [AllergyRecord] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [MedicineRequests] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                    UPDATE [DrugInteractions] SET TenantId = {defaultTenantId} WHERE TenantId = 0;
                ");
            }

            // 1. Seed Roles
            if (!context.Roles.Any())
            {
                var roles = Enum.GetValues<RoleName>().Select(r => new Role { Name = r }).ToList();
                context.Roles.AddRange(roles);
                context.SaveChanges();
            }

            // Seed Manufacturers
            if (!context.Manufacturers.Any())
            {
                context.Manufacturers.AddRange(new List<Manufacturer>
                {
                    new Manufacturer { Name = "GSK", Address = "London, UK", LicenseNumber = "LIC-GSK-001", ContactEmail = "gsk@spmd.org", ContactPhone = "+44 20 8047 5000" },
                    new Manufacturer { Name = "Panadol", Address = "Brentford, London", LicenseNumber = "LIC-PAN-002", ContactEmail = "panadol@spmd.org", ContactPhone = "+44 20 8047 5001" },
                    new Manufacturer { Name = "Advil", Address = "Madison, NJ, USA", LicenseNumber = "LIC-ADV-003", ContactEmail = "advil@spmd.org", ContactPhone = "+1 973-660-5000" },
                    new Manufacturer { Name = "Zyrtec", Address = "New York, NY, USA", LicenseNumber = "LIC-ZYR-004", ContactEmail = "zyrtec@spmd.org", ContactPhone = "+1 212-291-8000" },
                    new Manufacturer { Name = "Glucophage", Address = "Darmstadt, Germany", LicenseNumber = "LIC-GLU-005", ContactEmail = "glucophage@spmd.org", ContactPhone = "+49 6151 72-0" },
                    new Manufacturer { Name = "Coumadin", Address = "Princeton, NJ, USA", LicenseNumber = "LIC-COU-006", ContactEmail = "coumadin@spmd.org", ContactPhone = "+1 609-252-4000" },
                    new Manufacturer { Name = "Bayer", Address = "Leverkusen, Germany", LicenseNumber = "LIC-BAY-007", ContactEmail = "bayer@spmd.org", ContactPhone = "+49 214 30-1" }
                });
                context.SaveChanges();
            }

            // 1a. Seed Master Data (Brands, Generic Names, Categories)
            if (!context.MedicineCategories.Any())
            {
                context.MedicineCategories.AddRange(new List<MedicineCategory>
                {
                    new MedicineCategory { Name = "Antibiotic" },
                    new MedicineCategory { Name = "Analgesic" },
                    new MedicineCategory { Name = "Antihistamine" },
                    new MedicineCategory { Name = "Antidiabetic" },
                    new MedicineCategory { Name = "Anticoagulant" }
                });
                context.SaveChanges();
            }

            if (!context.GenericNames.Any())
            {
                context.GenericNames.AddRange(new List<GenericName>
                {
                    new GenericName { Name = "Penicillin" },
                    new GenericName { Name = "Paracetamol" },
                    new GenericName { Name = "Ibuprofen" },
                    new GenericName { Name = "Cetirizine" },
                    new GenericName { Name = "Metformin" },
                    new GenericName { Name = "Warfarin" },
                    new GenericName { Name = "Aspirin" }
                });
                context.SaveChanges();
            }

            if (!context.Brands.Any())
            {
                context.Brands.AddRange(new List<Brand>
                {
                    new Brand { Name = "GSK" },
                    new Brand { Name = "Panadol" },
                    new Brand { Name = "Advil" },
                    new Brand { Name = "Zyrtec" },
                    new Brand { Name = "Glucophage" },
                    new Brand { Name = "Coumadin" },
                    new Brand { Name = "Bayer" }
                });
                context.SaveChanges();
            }

            // 2. Seed Medicines
            if (!context.Medicines.Any())
            {
                var catAntibiotic = context.MedicineCategories.First(c => c.Name == "Antibiotic");
                var catAnalgesic = context.MedicineCategories.First(c => c.Name == "Analgesic");

                var gPen = context.GenericNames.First(g => g.Name == "Penicillin");
                var gPara = context.GenericNames.First(g => g.Name == "Paracetamol");
                var gIbu = context.GenericNames.First(g => g.Name == "Ibuprofen");
                var gCet = context.GenericNames.First(g => g.Name == "Cetirizine");
                var gMet = context.GenericNames.First(g => g.Name == "Metformin");
                var gWar = context.GenericNames.First(g => g.Name == "Warfarin");
                var gAsp = context.GenericNames.First(g => g.Name == "Aspirin");

                var bGSK = context.Brands.First(b => b.Name == "GSK");
                var bPan = context.Brands.First(b => b.Name == "Panadol");
                var bAdv = context.Brands.First(b => b.Name == "Advil");
                var bZyr = context.Brands.First(b => b.Name == "Zyrtec");
                var bGlu = context.Brands.First(b => b.Name == "Glucophage");
                var bCou = context.Brands.First(b => b.Name == "Coumadin");
                var bBay = context.Brands.First(b => b.Name == "Bayer");

                var medicines = new List<Medicine>
                {
                    new Medicine { MedicineName = "Amoxicillin 500mg", BrandId = bGSK.BrandId, GenericNameId = gPen.GenericNameId, CategoryId = catAntibiotic.CategoryId, Strength = "500mg", DosageForm = "Capsule", StockThreshold = 50, PricePerUnit = 2.50m },
                    new Medicine { MedicineName = "Paracetamol 500mg", BrandId = bPan.BrandId, GenericNameId = gPara.GenericNameId, CategoryId = catAnalgesic.CategoryId, Strength = "500mg", DosageForm = "Tablet", StockThreshold = 100, PricePerUnit = 0.50m },
                    new Medicine { MedicineName = "Ibuprofen 400mg", BrandId = bAdv.BrandId, GenericNameId = gIbu.GenericNameId, CategoryId = catAnalgesic.CategoryId, Strength = "400mg", DosageForm = "Tablet", StockThreshold = 30, PricePerUnit = 1.00m },
                    new Medicine { MedicineName = "Cetirizine 10mg", BrandId = bZyr.BrandId, GenericNameId = gCet.GenericNameId, Strength = "10mg", DosageForm = "Tablet", StockThreshold = 20, PricePerUnit = 0.75m },
                    new Medicine { MedicineName = "Metformin 500mg", BrandId = bGlu.BrandId, GenericNameId = gMet.GenericNameId, Strength = "500mg", DosageForm = "Tablet", StockThreshold = 40, PricePerUnit = 1.20m },
                    new Medicine { MedicineName = "Warfarin 5mg", BrandId = bCou.BrandId, GenericNameId = gWar.GenericNameId, Strength = "5mg", DosageForm = "Tablet", StockThreshold = 10, PricePerUnit = 3.00m },
                    new Medicine { MedicineName = "Aspirin 81mg", BrandId = bBay.BrandId, GenericNameId = gAsp.GenericNameId, CategoryId = catAnalgesic.CategoryId, Strength = "81mg", DosageForm = "Tablet", StockThreshold = 50, PricePerUnit = 0.25m }
                };
                context.Medicines.AddRange(medicines);
                context.SaveChanges();

                // 3. Seed Batches for Medicines with BATC-M-XXX-00001 format
                var amox_med = medicines.First(m => m.MedicineName.Contains("Amoxicillin"));
                var para_med = medicines.First(m => m.MedicineName.Contains("Paracetamol"));
                var ibu_med = medicines.First(m => m.MedicineName.Contains("Ibuprofen"));
                var cet_med = medicines.First(m => m.MedicineName.Contains("Cetirizine"));

                var supplier = context.Suppliers.FirstOrDefault();

                context.MedicineBatches.AddRange(new List<MedicineBatch>
                {
                    // Amoxicillin Batches (M-001)
                    new MedicineBatch { 
                        MedicineId = amox_med.MedicineId, 
                        SupplierId = supplier?.SupplierId,
                        SystemBatchNumber = $"BATC-M-{amox_med.MedicineId:D3}-00001", 
                        ManufacturerBatchNumber = "LOT-AMX-2025-01",
                        ManufacturingDate = DateTime.UtcNow.AddMonths(-18),
                        ExpiryDate = DateTime.UtcNow.AddMonths(-1), 
                        InitialQuantity = 100,
                        QuantityAvailable = 0, 
                        UnitCost = 1.80m,
                        SellingPrice = 2.50m,
                        Location = "Shelf A-1",
                        Status = BatchStatus.Expired,
                        ReceivedAt = DateTime.UtcNow.AddMonths(-18),
                        RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } 
                    },
                    new MedicineBatch { 
                        MedicineId = amox_med.MedicineId, 
                        SupplierId = supplier?.SupplierId,
                        SystemBatchNumber = $"BATC-M-{amox_med.MedicineId:D3}-00002", 
                        ManufacturerBatchNumber = "LOT-AMX-2026-A2",
                        ManufacturingDate = DateTime.UtcNow.AddMonths(-6),
                        ExpiryDate = DateTime.UtcNow.AddMonths(2), 
                        InitialQuantity = 100,
                        QuantityAvailable = 45, 
                        UnitCost = 1.90m,
                        SellingPrice = 2.60m,
                        Location = "Shelf A-1",
                        Status = BatchStatus.Available,
                        ReceivedAt = DateTime.UtcNow.AddMonths(-6),
                        RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } 
                    },
                    new MedicineBatch { 
                        MedicineId = amox_med.MedicineId, 
                        SupplierId = supplier?.SupplierId,
                        SystemBatchNumber = $"BATC-M-{amox_med.MedicineId:D3}-00003", 
                        ManufacturerBatchNumber = "LOT-AMX-2026-B1",
                        ManufacturingDate = DateTime.UtcNow.AddMonths(-2),
                        ExpiryDate = DateTime.UtcNow.AddYears(2), 
                        InitialQuantity = 500,
                        QuantityAvailable = 480, 
                        UnitCost = 2.00m,
                        SellingPrice = 2.75m,
                        Location = "Shelf A-2",
                        Status = BatchStatus.Available,
                        ReceivedAt = DateTime.UtcNow.AddMonths(-2),
                        RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } 
                    },
                    
                    // Paracetamol Batches (M-002)
                    new MedicineBatch { 
                        MedicineId = para_med.MedicineId, 
                        SupplierId = supplier?.SupplierId,
                        SystemBatchNumber = $"BATC-M-{para_med.MedicineId:D3}-00001", 
                        ManufacturerBatchNumber = "LOT-PARA-26-01",
                        ManufacturingDate = DateTime.UtcNow.AddMonths(-4),
                        ExpiryDate = DateTime.UtcNow.AddMonths(5), 
                        InitialQuantity = 300,
                        QuantityAvailable = 150, 
                        UnitCost = 0.35m,
                        SellingPrice = 0.50m,
                        Location = "Shelf B-3",
                        Status = BatchStatus.Available,
                        ReceivedAt = DateTime.UtcNow.AddMonths(-4),
                        RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } 
                    },
                    new MedicineBatch { 
                        MedicineId = para_med.MedicineId, 
                        SupplierId = supplier?.SupplierId,
                        SystemBatchNumber = $"BATC-M-{para_med.MedicineId:D3}-00002", 
                        ManufacturerBatchNumber = "LOT-PARA-26-02",
                        ManufacturingDate = DateTime.UtcNow.AddMonths(-1),
                        ExpiryDate = DateTime.UtcNow.AddYears(1), 
                        InitialQuantity = 500,
                        QuantityAvailable = 500, 
                        UnitCost = 0.38m,
                        SellingPrice = 0.55m,
                        Location = "Shelf B-4",
                        Status = BatchStatus.Available,
                        ReceivedAt = DateTime.UtcNow.AddMonths(-1),
                        RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } 
                    },

                    // Ibuprofen Batch (M-003)
                    new MedicineBatch { 
                        MedicineId = ibu_med.MedicineId, 
                        SupplierId = supplier?.SupplierId,
                        SystemBatchNumber = $"BATC-M-{ibu_med.MedicineId:D3}-00001", 
                        ManufacturerBatchNumber = "LOT-IBU-2026",
                        ManufacturingDate = DateTime.UtcNow.AddMonths(-3),
                        ExpiryDate = DateTime.UtcNow.AddMonths(14), 
                        InitialQuantity = 200,
                        QuantityAvailable = 120, 
                        UnitCost = 0.70m,
                        SellingPrice = 1.00m,
                        Location = "Shelf C-1",
                        Status = BatchStatus.Available,
                        ReceivedAt = DateTime.UtcNow.AddMonths(-3),
                        RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } 
                    }
                });
                context.SaveChanges();
            }

            // Seed Separate Hierarchical Storage Entities (Warehouse -> Floor -> Room -> Rack -> Shelf)
            if (!context.Warehouses.Any())
            {
                var wh1 = new Warehouse { Name = "Main Central Warehouse", Code = "MCW", Address = "Block A, Main Hospital Campus" };
                var wh2 = new Warehouse { Name = "Hospital Cold Storage Depot", Code = "CSD", Address = "Block C, Biologicals Complex" };
                context.Warehouses.AddRange(wh1, wh2);
                context.SaveChanges();

                var f1_wh1 = new Floor { WarehouseId = wh1.WarehouseId, Name = "Ground Floor", Code = "GF", FloorNumber = 0 };
                var f2_wh1 = new Floor { WarehouseId = wh1.WarehouseId, Name = "1st Floor", Code = "1F", FloorNumber = 1 };
                var f1_wh2 = new Floor { WarehouseId = wh2.WarehouseId, Name = "Ground Floor (Cold Hub)", Code = "GF", FloorNumber = 0 };
                context.Floors.AddRange(f1_wh1, f2_wh1, f1_wh2);
                context.SaveChanges();

                var r1_f1 = new Room { FloorId = f1_wh1.FloorId, Name = "Room 101 (General Tablets & Syrups)", Code = "R101", TemperatureClass = "Ambient (15-25°C)" };
                var r2_f1 = new Room { FloorId = f1_wh1.FloorId, Name = "Room 102 (IV Fluids & Injectables)", Code = "R102", TemperatureClass = "Ambient (15-25°C)" };
                var r1_f2 = new Room { FloorId = f2_wh1.FloorId, Name = "Controlled Vault 201 (Narcotics)", Code = "V201", TemperatureClass = "Controlled Ambient" };
                var r1_wh2 = new Room { FloorId = f1_wh2.FloorId, Name = "Cold Room 102 (Biologicals & Vaccines)", Code = "CR102", TemperatureClass = "Cold Chain (2-8°C)" };
                context.Rooms.AddRange(r1_f1, r2_f1, r1_f2, r1_wh2);
                context.SaveChanges();

                var rk1_r1 = new Rack { RoomId = r1_f1.RoomId, Name = "Rack-A1", Code = "RA1" };
                var rk2_r1 = new Rack { RoomId = r1_f1.RoomId, Name = "Rack-A2", Code = "RA2" };
                var rk3_r1 = new Rack { RoomId = r1_f1.RoomId, Name = "Rack-B1", Code = "RB1" };
                var rk1_wh2 = new Rack { RoomId = r1_wh2.RoomId, Name = "Refrigerated Bay C-1", Code = "RC1" };
                var rk1_vault = new Rack { RoomId = r1_f2.RoomId, Name = "Secure Locker V-1", Code = "RV1" };
                context.Racks.AddRange(rk1_r1, rk2_r1, rk3_r1, rk1_wh2, rk1_vault);
                context.SaveChanges();

                var sh1 = new Shelf { RackId = rk1_r1.RackId, Name = "Shelf-01", Code = "S01", MaxCapacityUnits = 500 };
                var sh2 = new Shelf { RackId = rk1_r1.RackId, Name = "Shelf-02", Code = "S02", MaxCapacityUnits = 500 };
                var sh3 = new Shelf { RackId = rk2_r1.RackId, Name = "Shelf-01", Code = "S01", MaxCapacityUnits = 500 };
                var sh4 = new Shelf { RackId = rk3_r1.RackId, Name = "Shelf-01", Code = "S01", MaxCapacityUnits = 400 };
                var sh5 = new Shelf { RackId = rk1_wh2.RackId, Name = "Shelf-01 (Cold)", Code = "S01", MaxCapacityUnits = 300 };
                var sh6 = new Shelf { RackId = rk1_wh2.RackId, Name = "Shelf-02 (Cold)", Code = "S02", MaxCapacityUnits = 300 };
                var sh7 = new Shelf { RackId = rk1_vault.RackId, Name = "Tier-01 (Vault)", Code = "T01", MaxCapacityUnits = 100 };
                context.Shelves.AddRange(sh1, sh2, sh3, sh4, sh5, sh6, sh7);
                context.SaveChanges();

                // Allocate existing seeded batches to shelves
                var batches = context.MedicineBatches.ToList();
                foreach (var b in batches)
                {
                    if (b.QuantityAvailable > 0)
                    {
                        // Split allocation example: 70% in shelf 1, 30% in shelf 2
                        int firstQty = (int)(b.QuantityAvailable * 0.7);
                        int secondQty = b.QuantityAvailable - firstQty;

                        context.BatchStorageAllocations.Add(new BatchStorageAllocation
                        {
                            MedicineBatchId = b.MedicineBatchId,
                            ShelfId = sh1.ShelfId,
                            Quantity = firstQty,
                            Notes = "Initial Primary Stock Allocation"
                        });

                        if (secondQty > 0)
                        {
                            context.BatchStorageAllocations.Add(new BatchStorageAllocation
                            {
                                MedicineBatchId = b.MedicineBatchId,
                                ShelfId = sh2.ShelfId,
                                Quantity = secondQty,
                                Notes = "Overflow / Secondary Shelf Allocation"
                            });
                        }
                    }
                }
                context.SaveChanges();
            }

            // 4. Seed Users (Doctor, Pharmacist, Patient)
            var superAdminRole = context.Roles.FirstOrDefault(r => r.Name == RoleName.SuperAdmin);
            if (superAdminRole == null)
            {
                // Fallback: If roles aren't seeded for some reason, re-seed them
                var roles = Enum.GetValues<RoleName>().Select(r => new Role { Name = r }).ToList();
                context.Roles.AddRange(roles);
                context.SaveChanges();
                superAdminRole = context.Roles.First(r => r.Name == RoleName.SuperAdmin);
            }
            
            // Ensure 'admin@spmd.org' user exists with 'admin' password
            var adminUser = context.Users.Include(u => u.Role).FirstOrDefault(u => u.Email == "admin@spmd.org" || (u.Role != null && u.Role.Name == RoleName.SuperAdmin));
            if (adminUser == null)
            {
                adminUser = new User
                {
                    Email = "admin@spmd.org",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
                    RoleId = superAdminRole.RoleId,
                    IsActive = true,
                    Gender = "Other",
                    RequiresPasswordChange = false
                };
                context.Users.Add(adminUser);
            }
            else
            {
                // Update existing admin to the requested credentials
                adminUser.Email = "admin@spmd.org";
                adminUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin");
                adminUser.RoleId = superAdminRole.RoleId; // Ensure it has correct role
                adminUser.IsActive = true;
                adminUser.Gender = "Other";
                adminUser.RequiresPasswordChange = false;
                context.Users.Update(adminUser);
            }
            context.SaveChanges();
            
            // Set Hospital ID for Admin
            if (string.IsNullOrEmpty(adminUser.HospitalId))
            {
                adminUser.HospitalId = $"SA-{adminUser.UserId:D3}";
                context.SaveChanges();
            }

            if (!context.Users.Any(u => u.Email != "admin@spmd.org"))
            {
                var doctorRole = context.Roles.FirstOrDefault(r => r.Name == RoleName.Doctor);
                var pharmacistRole = context.Roles.FirstOrDefault(r => r.Name == RoleName.Pharmacist);
                var patientRole = context.Roles.FirstOrDefault(r => r.Name == RoleName.Patient);

                if (doctorRole != null && pharmacistRole != null && patientRole != null)
                {
                    var doctorUser = new User 
                    { 
                        Email = "dr.smith@spmd.org", 
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"), 
                        RoleId = doctorRole.RoleId,
                        Gender = "Male",
                        IsActive = true
                    };

                    var pharmacistUser = new User 
                    { 
                        Email = "ph.jones@spmd.org", 
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"), 
                        RoleId = pharmacistRole.RoleId,
                        Gender = "Female",
                        IsActive = true
                    };

                    var patientUser = new User 
                    { 
                        Email = "jdoe@gmail.com", 
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"), 
                        RoleId = patientRole.RoleId,
                        Gender = "Male",
                        IsActive = true
                    };

                    context.Users.AddRange(doctorUser, pharmacistUser, patientUser);
                    context.SaveChanges();

                    // Set Hospital IDs
                    doctorUser.HospitalId = $"D-{doctorUser.UserId:D3}";
                    pharmacistUser.HospitalId = $"PH-{pharmacistUser.UserId:D3}";
                    patientUser.HospitalId = $"P-{patientUser.UserId:D3}";
                    context.SaveChanges();

                    // 5. Create Profiles
                    context.Doctors.Add(new Doctor { UserId = doctorUser.UserId, FirstName = "John", LastName = "Smith", Speciality = "General Physician" });
                    context.Pharmacists.Add(new Pharmacist { UserId = pharmacistUser.UserId, FirstName = "Sarah", LastName = "Jones" });
                    
                    var patient = new Patient 
                    { 
                        UserId = patientUser.UserId, 
                        FirstName = "John", 
                        LastName = "Doe", 
                        Gender = "Male", 
                        Phone = "1234567890", 
                        Email = "jdoe@gmail.com", 
                        Address = "123 Medical St" 
                    };
                    context.Patients.Add(patient);
                    context.SaveChanges();

                    // 6. Seed Allergies for John Doe
                    var amox = context.Medicines.First(m => m.MedicineName.Contains("Amoxicillin"));
                    context.AllergyRecords.Add(new AllergyRecord 
                    { 
                        PatientId = patient.PatientId, 
                        Substance = "Penicillin", 
                        Reaction = "Anaphylaxis", 
                        Severity = SeverityLevel.Severe,
                        MedicineId = amox.MedicineId
                    });

                    // Add another patient with mild allergy
                    var jane = new Patient 
                    { 
                        FirstName = "Jane", 
                        LastName = "Smith", 
                        Gender = "Female", 
                        Phone = "987-654-3210", 
                        Email = "jane@example.com", 
                        Address = "456 Health Ave" 
                    };
                    context.Patients.Add(jane);
                    context.SaveChanges();

                    context.AllergyRecords.Add(new AllergyRecord 
                    { 
                        PatientId = jane.PatientId, 
                        Substance = "NSAIDs", 
                        Reaction = "Mild Rash", 
                        Severity = SeverityLevel.Low 
                    });
                    context.SaveChanges();
                }
            }

            // 7. Seed Drug Interactions
            if (!context.DrugInteractions.Any())
            {
                context.DrugInteractions.AddRange(new List<DrugInteraction>
                {
                    new DrugInteraction 
                    { 
                        GenericNameA = "Warfarin", 
                        GenericNameB = "Aspirin", 
                        Description = "Increased risk of bleeding due to additive antiplatelet effects and anticoagulant activity.",
                        Severity = SeverityLevel.Severe
                    },
                    new DrugInteraction 
                    { 
                        GenericNameA = "Lisinopril", 
                        GenericNameB = "Spironolactone", 
                        Description = "Increased risk of hyperkalemia (high potassium levels).",
                        Severity = SeverityLevel.Moderate
                    },
                    new DrugInteraction
                    {
                        GenericNameA = "Ibuprofen",
                        GenericNameB = "Warfarin",
                        Description = "NSAIDs may enhance the anticoagulant effect of Warfarin.",
                        Severity = SeverityLevel.Severe
                    }
                });
                context.SaveChanges();
            }

            // 8. Seed Dynamic Procurement & Logistics Options
            if (!context.ProcurementOptions.Any())
            {
                var options = new List<ProcurementOption>
                {
                    // Payment Terms
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentTerm, Name = "Net 30 Days", Description = "Settlement within 30 days of invoice receipt", DisplayOrder = 1 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentTerm, Name = "Net 15 Days", Description = "Expedited settlement within 15 days", DisplayOrder = 2 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentTerm, Name = "100% Advance Payment", Description = "Full prepayment before shipment dispatch", DisplayOrder = 3 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentTerm, Name = "Cash on Delivery (COD)", Description = "Settlement upon physical verification at dock", DisplayOrder = 4 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentTerm, Name = "Letter of Credit (L/C)", Description = "Bank-guaranteed trade financing", DisplayOrder = 5 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentTerm, Name = "50% Advance / 50% on GRN", Description = "Half on order, balance on goods verification", DisplayOrder = 6 },

                    // Payment Methods
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentMethod, Name = "Bank Transfer / Wire", Description = "Direct RTGS / NEFT / Wire transfer", DisplayOrder = 1 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentMethod, Name = "Account Payee Cheque", Description = "Hospital treasury cheque", DisplayOrder = 2 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentMethod, Name = "Digital Wallet / UPI", Description = "Instant corporate digital transfer", DisplayOrder = 3 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentMethod, Name = "Corporate Credit Card", Description = "Institutional procurement card", DisplayOrder = 4 },
                    new ProcurementOption { OptionType = ProcurementOptionType.PaymentMethod, Name = "Cash Disbursement", Description = "Petty cash clinical settlement", DisplayOrder = 5 },

                    // Shipping Methods
                    new ProcurementOption { OptionType = ProcurementOptionType.ShippingMethod, Name = "Standard Road Freight", Description = "Regular surface transport", DisplayOrder = 1 },
                    new ProcurementOption { OptionType = ProcurementOptionType.ShippingMethod, Name = "Refrigerated Cold-Chain Van", Description = "Active continuous temperature-controlled van", DisplayOrder = 2 },
                    new ProcurementOption { OptionType = ProcurementOptionType.ShippingMethod, Name = "Express Air Cargo", Description = "Rapid priority flight freight", DisplayOrder = 3 },
                    new ProcurementOption { OptionType = ProcurementOptionType.ShippingMethod, Name = "Dedicated Medical Courier", Description = "Urgent bio-pharma door-to-door courier", DisplayOrder = 4 },

                    // Storage Temperature Classes
                    new ProcurementOption { OptionType = ProcurementOptionType.StorageTemperatureClass, Name = "Ambient (15-25°C)", Description = "Standard room temperature storage", DisplayOrder = 1 },
                    new ProcurementOption { OptionType = ProcurementOptionType.StorageTemperatureClass, Name = "Cold Chain (2-8°C)", Description = "Refrigerated vaccine and biological storage", DisplayOrder = 2 },
                    new ProcurementOption { OptionType = ProcurementOptionType.StorageTemperatureClass, Name = "Deep Freeze (-20°C)", Description = "Ultra-cold temperature storage", DisplayOrder = 3 },
                    new ProcurementOption { OptionType = ProcurementOptionType.StorageTemperatureClass, Name = "Controlled Room Temp", Description = "Humidity and climate-regulated room", DisplayOrder = 4 },

                    // Freight Terms
                    new ProcurementOption { OptionType = ProcurementOptionType.FreightTerm, Name = "Prepaid by Supplier (DDP)", Description = "Delivered Duty Paid - freight covered by vendor", DisplayOrder = 1 },
                    new ProcurementOption { OptionType = ProcurementOptionType.FreightTerm, Name = "Collect on Delivery (FOB)", Description = "Free on Board - freight payable by hospital", DisplayOrder = 2 },
                    new ProcurementOption { OptionType = ProcurementOptionType.FreightTerm, Name = "Cost, Insurance & Freight (CIF)", Description = "Freight and transit insurance included", DisplayOrder = 3 },
                    new ProcurementOption { OptionType = ProcurementOptionType.FreightTerm, Name = "Ex-Works (EXW)", Description = "Pickup directly from supplier premises", DisplayOrder = 4 }
                };

                context.ProcurementOptions.AddRange(options);
                context.SaveChanges();
            }

            // 8. DATA CORRECTION: Update all existing users to the new prefix format
            var allUsers = context.Users.Include(u => u.Role).ToList();
            bool changed = false;
            foreach (var u in allUsers)
            {
                if (u.Role == null) continue;
                
                string newPrefix = u.Role.Name switch
                {
                    RoleName.Patient => "P-",
                    RoleName.Pharmacist => "PH-",
                    RoleName.Doctor => "D-",
                    RoleName.Admin => "A-",
                    RoleName.SuperAdmin => "SA-",
                    _ => "U-"
                };

                string expectedId = $"{newPrefix}{u.UserId:D3}";

                if (u.HospitalId != expectedId)
                {
                    u.HospitalId = expectedId;
                    changed = true;
                }
            }
            if (changed) context.SaveChanges();
        }
    }
}
