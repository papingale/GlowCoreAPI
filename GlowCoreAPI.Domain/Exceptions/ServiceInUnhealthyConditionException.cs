namespace GlowCoreAPI.Domain.Exceptions
{
    public class ServiceInUnhealthyConditionException : Exception
    {
        private readonly List<string> failedCheckNames;

        public override string Message
        {
            get
            {
                string msg = base.Message;
                foreach (string name in failedCheckNames)
                {
                    msg += string.Format("\nHealth Check '{0}' FAILED", name);
                }
                return msg;
            }
        }
        public ServiceInUnhealthyConditionException(List<string> failedCheckNames)
            : base("Service in unhealthy condition")
        {
            this.failedCheckNames = failedCheckNames;
        }
    }
}
