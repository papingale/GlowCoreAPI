using GlowCoreAPI.Domain.Exceptions;

namespace GlowCoreAPI.Infrastructure.Monitoring
{
    public class MonitoringService : IMonitoringService
    {
        private readonly List<IMonitoringHealthCheck> healthChecks = new List<IMonitoringHealthCheck>();
        public void CheckServiceHealth()
        {
            List<string> failedCheckNames = new List<string>();
            foreach (IMonitoringHealthCheck healthCheck in healthChecks)
            {
                if (healthCheck.PerformHealthCheck() == MonitoringHealthCheckResult.FAILED)
                {
                    failedCheckNames.Add(healthCheck.Name);
                }
            }
            if (failedCheckNames.Count > 0)
            {
                throw new ServiceInUnhealthyConditionException(failedCheckNames);
            }
        }

        protected void RegisterMonitoringHealthCheck(IMonitoringHealthCheck healthCheck)
        {
            healthChecks.Add(healthCheck);
        }
    }
}
