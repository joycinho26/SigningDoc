namespace SigningDocApi.Middlewares
{
    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;
        //private const string TenantHeaderKey = "X-Tenant-ID";

        public TenantResolutionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant();

            if (path != null && (path.Contains("/swagger") || path.Contains("/health")))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.ContainsKey("X-Tenant-ID") ||
                string.IsNullOrWhiteSpace(context.Request.Headers["X-Tenant-ID"]))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Multi-tenancy isolation failure: 'X-Tenant-ID' header is required." });
                return;
            }

            await _next(context);
        }

    }
}