using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using System.Linq;

namespace SPMD.Tests
{
    public class PageAuthorizationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public PageAuthorizationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Use InMemory DB
                    var descriptors = services.Where(d => d.ServiceType.Name.Contains("DbContextOptions") || d.ServiceType.Name.Contains("DbConnection")).ToList();
                    foreach (var d in descriptors)
                    {
                        services.Remove(d);
                    }
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("UnauthTestDb");
                    });
                });
            });
        }

        [Theory]
        [InlineData("/Admin/Analytics")]
        [InlineData("/Admin/AuditLogs")]
        [InlineData("/Admin/Users")]
        [InlineData("/Doctor/Index")]
        [InlineData("/Pharmacist/Index")]
        [InlineData("/Patients/Search")]
        [InlineData("/Prescriptions/Create")]
        [InlineData("/Dispensing/Queue")]
        [InlineData("/Inventory/Dashboard")]
        public async Task UnauthenticatedUser_IsRedirectedToLogin(string url)
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            var response = await client.GetAsync(url);
            
            // Should redirect
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

            // Should redirect to Login
            Assert.StartsWith("http://localhost/Account/Login", response.Headers.Location?.ToString());
        }
    }
}
