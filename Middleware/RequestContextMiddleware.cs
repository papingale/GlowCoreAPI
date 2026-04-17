using Azure.Core;

namespace GlowCoreAPI.Middleware
{
    public class RequestContextMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Items["RequestContext"] = new RequestContext
            {
                TenantId = context.Request.Headers["x-tenant-id"],
                CorrelationId = context.Request.Headers["x-correlation-id"],
                BearerToken = context.Request.Headers["Authorization"],
                SubscriptionKey = context.Request.Headers["Ocp-Apim-Subscription-Key"],
            };

            await _next(context);
        }
    }
}
