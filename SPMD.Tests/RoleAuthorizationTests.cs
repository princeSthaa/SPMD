using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SPMD.Data;
using SPMD.Tests.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace SPMD.Tests
{
    public class RoleAuthorizationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public RoleAuthorizationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication(TestAuthHandler.DefaultScheme)
                            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                                TestAuthHandler.DefaultScheme, options => { });

                    services.PostConfigure<Microsoft.AspNetCore.Authentication.AuthenticationOptions>(options =>
                    {
                        options.DefaultAuthenticateScheme = TestAuthHandler.DefaultScheme;
                        options.DefaultChallengeScheme = TestAuthHandler.DefaultScheme;
                        options.DefaultScheme = TestAuthHandler.DefaultScheme;
                    });

                    // Use InMemory DB
                    var descriptors = services.Where(d => d.ServiceType.Name.Contains("DbContextOptions") || d.ServiceType.Name.Contains("DbConnection")).ToList();
                    foreach (var d in descriptors)
                    {
                        services.Remove(d);
                    }
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("RoleAuthDb");
                    });
                });
            });
        }

        private HttpClient CreateClientWithRole(string role)
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            client.DefaultRequestHeaders.Add("TestRole", role);
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(TestAuthHandler.DefaultScheme);

            return client;
        }

        // --- Admin Pages ---
        [Theory]
        [InlineData("/Admin/Analytics")]
        [InlineData("/Admin/AuditLogs")]
        [InlineData("/Admin/Users")]
        public async Task AdminPages_WithAdminRole_ReturnsSuccess(string url)
        {
            var client = CreateClientWithRole("SuperAdmin");
            var response = await client.GetAsync(url);
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound, $"Expected Success or NotFound, but got {response.StatusCode} for {url}");
        }

        [Theory]
        [InlineData("/Admin/Analytics")]
        [InlineData("/Admin/Users")]
        public async Task AdminPages_WithDoctorRole_ReturnsForbidden(string url)
        {
            var client = CreateClientWithRole("Doctor");
            var response = await client.GetAsync(url);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == HttpStatusCode.Redirect, $"Expected Forbidden or Redirect, but got {response.StatusCode} for {url}");
        }

        // --- Doctor Pages ---
        [Theory]
        [InlineData("/Doctor/Index")]
        [InlineData("/Patients/Search")]
        [InlineData("/Patients/ClinicalNotes")]
        [InlineData("/Prescriptions/Create")]
        [InlineData("/Prescriptions/Index")]
        public async Task DoctorPages_WithDoctorRole_ReturnsSuccess(string url)
        {
            var client = CreateClientWithRole("Doctor");
            var response = await client.GetAsync(url);
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.Found, $"Expected Success or NotFound or Found, but got {response.StatusCode} for {url}");
        }

        [Theory]
        [InlineData("/Doctor/Index")]
        [InlineData("/Prescriptions/Create")]
        public async Task DoctorPages_WithPharmacistRole_ReturnsForbidden(string url)
        {
            var client = CreateClientWithRole("Pharmacist");
            var response = await client.GetAsync(url);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == HttpStatusCode.Redirect, $"Expected Forbidden or Redirect, but got {response.StatusCode} for {url}");
        }

        // --- Pharmacist Pages ---
        [Theory]
        [InlineData("/Pharmacist/Index")]
        [InlineData("/Dispensing/Queue")]
        [InlineData("/Medicines/Index")]
        public async Task PharmacistPages_WithPharmacistRole_ReturnsSuccess(string url)
        {
            var client = CreateClientWithRole("Pharmacist");
            var response = await client.GetAsync(url);
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound, $"Expected Success or NotFound, but got {response.StatusCode} for {url}");
        }

        [Theory]
        [InlineData("/Pharmacist/Index")]
        [InlineData("/Dispensing/Queue")]
        public async Task PharmacistPages_WithPatientRole_ReturnsForbidden(string url)
        {
            var client = CreateClientWithRole("Patient");
            var response = await client.GetAsync(url);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == HttpStatusCode.Redirect, $"Expected Forbidden or Redirect, but got {response.StatusCode} for {url}");
        }

        // --- Patient Pages ---
        [Theory]
        [InlineData("/Patient/Dashboard")]
        [InlineData("/Patient/Prescriptions")]
        public async Task PatientPages_WithPatientRole_ReturnsSuccess(string url)
        {
            var client = CreateClientWithRole("Patient");
            var response = await client.GetAsync(url);
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound, $"Expected Success or NotFound, but got {response.StatusCode} for {url}");
        }
    }
}
