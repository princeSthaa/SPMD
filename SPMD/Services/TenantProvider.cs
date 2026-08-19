using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace SPMD.Services
{
    public class TenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? GetTenantId()
        {
            if (_httpContextAccessor.HttpContext == null)
            {
                return 1; // Default tenant for background tasks and startup seeding
            }

            var tenantClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("TenantId")?.Value;
            if (int.TryParse(tenantClaim, out int tenantId) && tenantId > 0)
            {
                return tenantId;
            }
            return 1; // Fallback to default tenant
        }
    }
}
