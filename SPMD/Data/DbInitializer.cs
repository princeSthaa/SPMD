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
                defaultTenant = new Tenant { Name = "SPMD Default Hospital", ContactEmail = "admin@spmd.org", CreatedAt = DateTime.UtcNow, IsActive = true };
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

                // 3. Seed Batches for Medicines
                var amox_med = medicines.First(m => m.MedicineName.Contains("Amoxicillin"));
                var para_med = medicines.First(m => m.MedicineName.Contains("Paracetamol"));

                context.MedicineBatches.AddRange(new List<MedicineBatch>
                {
                    // Expired batch
                    new MedicineBatch { MedicineId = amox_med.MedicineId, SystemBatchNumber = "AMX-EXP-01", ExpiryDate = DateTime.UtcNow.AddMonths(-1), QuantityAvailable = 100, RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } },
                    // Soon to expire batch (FEFO test)
                    new MedicineBatch { MedicineId = amox_med.MedicineId, SystemBatchNumber = "AMX-FEFO-01", ExpiryDate = DateTime.UtcNow.AddMonths(1), QuantityAvailable = 50, RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } },
                    // Long term batch
                    new MedicineBatch { MedicineId = amox_med.MedicineId, SystemBatchNumber = "AMX-OK-01", ExpiryDate = DateTime.UtcNow.AddYears(2), QuantityAvailable = 500, RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } },
                    
                    // Paracetamol batches
                    new MedicineBatch { MedicineId = para_med.MedicineId, SystemBatchNumber = "PARA-01", ExpiryDate = DateTime.UtcNow.AddMonths(6), QuantityAvailable = 200, RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } },
                    new MedicineBatch { MedicineId = para_med.MedicineId, SystemBatchNumber = "PARA-02", ExpiryDate = DateTime.UtcNow.AddYears(1), QuantityAvailable = 300, RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 } }
                });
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
                    RequiresPasswordChange = true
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
