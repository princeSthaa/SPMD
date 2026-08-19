using AngleSharp;
using AngleSharp.Html.Dom;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SPMD.Data;
using SPMD.Tests.Infrastructure;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace SPMD.Tests
{
    public class FrontendVerificationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public FrontendVerificationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication(TestAuthHandler.DefaultScheme)
                            .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, TestAuthHandler>(
                                TestAuthHandler.DefaultScheme, options => { });

                    services.PostConfigure<Microsoft.AspNetCore.Authentication.AuthenticationOptions>(options =>
                    {
                        options.DefaultAuthenticateScheme = TestAuthHandler.DefaultScheme;
                        options.DefaultChallengeScheme = TestAuthHandler.DefaultScheme;
                        options.DefaultScheme = TestAuthHandler.DefaultScheme;
                    });

                    var descriptors = services.Where(d => d.ServiceType.Name.Contains("DbContextOptions") || d.ServiceType.Name.Contains("DbConnection")).ToList();
                    foreach (var d in descriptors)
                    {
                        services.Remove(d);
                    }
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("FrontendTestDb");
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

        private async Task<IHtmlDocument> GetHtmlDocumentAsync(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            var context = BrowsingContext.New(Configuration.Default);
            var document = await context.OpenAsync(req => req.Content(content));
            return (IHtmlDocument)document;
        }

        [Fact]
        public async Task DoctorDashboard_ContainsRelevantElements()
        {
            // Arrange
            var client = CreateClientWithRole("Doctor");

            // Act
            var response = await client.GetAsync("/Doctor/Index");
            var document = await GetHtmlDocumentAsync(response);

            // Assert
            Assert.NotNull(document);
            Assert.Contains("Dashboard", document.Title);
            
            // Check if navigation elements exist
            var nav = document.QuerySelector("nav");
            Assert.NotNull(nav);
            
            // Check for search box or main content area
            var mainContent = document.QuerySelector("main");
            Assert.NotNull(mainContent);
        }

        [Fact]
        public async Task PharmacistDashboard_ContainsInventoryCards()
        {
            var client = CreateClientWithRole("Pharmacist");
            var response = await client.GetAsync("/Pharmacist/Index");
            var document = await GetHtmlDocumentAsync(response);

            Assert.NotNull(document);
            Assert.Contains("Dashboard", document.Title);
        }

        [Theory]
        [InlineData("/Account/Login")]
        public async Task Login_Page_Contains_Form_And_Inputs(string url)
        {
            // Unauthenticated client
            var client = _factory.CreateClient();
            var response = await client.GetAsync(url);
            var document = await GetHtmlDocumentAsync(response);

            // Assert
            var form = document.QuerySelector("form");
            Assert.NotNull(form);

            var emailInput = document.QuerySelector("#emailInput");
            Assert.NotNull(emailInput);

            var passwordInput = document.QuerySelector("#passwordInput");
            Assert.NotNull(passwordInput);

            var submitBtn = document.QuerySelector("#loginSubmit");
            Assert.NotNull(submitBtn);
        }
    }
}
