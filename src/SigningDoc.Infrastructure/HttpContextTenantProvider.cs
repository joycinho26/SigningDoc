using Microsoft.AspNetCore.Http;
using SigningDoc.Domain.Common;

namespace SigningDoc.Infrastructure
{
    public class HttpContextTenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string TenantHeaderKey = "X-Tenant-ID";

        public HttpContextTenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetTenantId()
        {
            // Extract the workspace scope safely from the raw network requests
            if (_httpContextAccessor.HttpContext?.Request.Headers.TryGetValue(TenantHeaderKey, out var tenantId) == true)
            {
                return tenantId.ToString();
            }

            return null;
        }
    }
}