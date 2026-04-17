

namespace GlowCoreAPI.Infrastructure.Monitoring
{
    public interface IMonitoringHealthCheck
    {
        string Name { get; }
        MonitoringHealthCheckResult PerformHealthCheck();
    }
}
