namespace GlowCoreAPI.Middleware
{
    public class RequestContext
    {
        public string TenantId { get; set; } = default!;
        public string CorrelationId { get; set; } = default!;

        public string BearerToken { get; set; } = default!;

        public string SubscriptionKey { get; set; } = default!;

    }

}
