using Microsoft.EntityFrameworkCore;
using Moq;
using SPMD.Data;
using SPMD.Models;
using SPMD.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SPMD.Tests
{
    public class MultiTenancyTests
    {
        private AppDbContext GetDbContext(int tenantId)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "SpmdTestDb")
                .Options;

            var mockTenantProvider = new Mock<ITenantProvider>();
            mockTenantProvider.Setup(m => m.GetTenantId()).Returns(tenantId);

            return new AppDbContext(options, mockTenantProvider.Object);
        }

        [Fact]
        public async Task DbContext_IsolatesData_ByTenantId()
        {
            // Arrange: Seed database with data from two tenants
            var dbContext1 = GetDbContext(1);
            var dbContext2 = GetDbContext(2);

            // Ensure DB is clean
            dbContext1.Database.EnsureDeleted();
            dbContext1.Database.EnsureCreated();

            // Tenant 1 adds a patient
            dbContext1.Patients.Add(new Patient { FirstName = "John", LastName = "Doe", Gender = "Male" });
            await dbContext1.SaveChangesAsync();

            // Tenant 2 adds a patient
            dbContext2.Patients.Add(new Patient { FirstName = "Jane", LastName = "Smith", Gender = "Female" });
            await dbContext2.SaveChangesAsync();

            // Act: Query patients
            var tenant1Patients = await dbContext1.Patients.ToListAsync();
            var tenant2Patients = await dbContext2.Patients.ToListAsync();

            // Assert
            Assert.Single(tenant1Patients);
            Assert.Equal("John", tenant1Patients[0].FirstName);
            Assert.Equal(1, tenant1Patients[0].TenantId);

            Assert.Single(tenant2Patients);
            Assert.Equal("Jane", tenant2Patients[0].FirstName);
            Assert.Equal(2, tenant2Patients[0].TenantId);
        }
    }
}
