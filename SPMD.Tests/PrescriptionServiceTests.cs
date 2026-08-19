using Microsoft.EntityFrameworkCore;
using Moq;
using SPMD.Data;
using SPMD.Models;
using SPMD.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

using Microsoft.AspNetCore.SignalR;
using SPMD.Hubs;
using SPMD.Data.Repositories;

namespace SPMD.Tests
{
    public class PrescriptionServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var mockTenantProvider = new Mock<ITenantProvider>();
            mockTenantProvider.Setup(m => m.GetTenantId()).Returns(1);

            return new AppDbContext(options, mockTenantProvider.Object);
        }

        private PrescriptionService GetService(AppDbContext context)
        {
            var mockRepo = new Mock<IRepository<Prescription>>();
            var mockHub = new Mock<IHubContext<NotificationHub>>();
            return new PrescriptionService(mockRepo.Object, context, mockHub.Object);
        }

        [Fact]
        public async Task AddPrescription_WithSevereDDI_ThrowsException()
        {
            // Arrange
            var dbContext = GetDbContext();
            
            // Seed a patient and two interacting drugs
            var patient = new Patient { FirstName = "John", LastName = "Doe", Gender = "Male" };
            dbContext.Patients.Add(patient);

            var drugA = new Medicine { MedicineName = "Warfarin", GenericName = new GenericName { Name = "Warfarin" } };
            var drugB = new Medicine { MedicineName = "Aspirin", GenericName = new GenericName { Name = "Aspirin" } };
            dbContext.Medicines.AddRange(drugA, drugB);

            dbContext.DrugInteractions.Add(new DrugInteraction 
            {
                GenericNameA = "Warfarin",
                GenericNameB = "Aspirin",
                Severity = SeverityLevel.Severe,
                Description = "High risk of bleeding"
            });

            // The patient already has an active prescription for Drug A
            var previousPrescription = new Prescription { Patient = patient, Status = PrescriptionStatus.Issued };
            previousPrescription.Items.Add(new PrescriptionItem { Medicine = drugA, Status = PrescriptionStatus.Issued });
            dbContext.Prescriptions.Add(previousPrescription);
            await dbContext.SaveChangesAsync();

            var service = GetService(dbContext);

            // Act & Assert
            // The doctor is trying to prescribe Drug B
            var newPrescription = new Prescription 
            {
                PatientId = patient.PatientId,
                Items = new List<PrescriptionItem> { new PrescriptionItem { MedicineId = drugB.MedicineId, Quantity = 10 } }
            };
            
            var exception = await Assert.ThrowsAsync<Exception>(() => 
                service.IssuePrescriptionAsync(newPrescription));

            Assert.Contains("Drug Interaction", exception.Message);
        }

        [Fact]
        public async Task AddPrescription_WithSevereAllergy_ThrowsException()
        {
            // Arrange
            var dbContext = GetDbContext();
            
            var patient = new Patient { FirstName = "Jane", LastName = "Smith", Gender = "Female" };
            dbContext.Patients.Add(patient);

            var medicine = new Medicine { MedicineName = "Amoxicillin", GenericName = new GenericName { Name = "Amoxicillin" } };
            dbContext.Medicines.Add(medicine);

            // Patient has a severe allergy to this medicine
            dbContext.AllergyRecords.Add(new AllergyRecord 
            {
                Patient = patient,
                Medicine = medicine,
                Severity = SeverityLevel.Severe,
                Reaction = "Anaphylaxis"
            });

            await dbContext.SaveChangesAsync();

            var service = GetService(dbContext);

            // Act & Assert
            var newPrescription = new Prescription 
            {
                PatientId = patient.PatientId,
                Items = new List<PrescriptionItem> { new PrescriptionItem { MedicineId = medicine.MedicineId, Quantity = 14 } }
            };
            
            var exception = await Assert.ThrowsAsync<Exception>(() => 
                service.IssuePrescriptionAsync(newPrescription));

            Assert.Contains("Patient is allergic to", exception.Message);
        }
    }
}
