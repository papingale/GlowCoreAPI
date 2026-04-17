namespace GlowCoreAPI.Domain.Exceptions
{
    public class DataValidationException : Exception
    {
        private readonly List<string> validationErrors = new List<string>();

        public override string Message => this.ToString();

        public DataValidationException(string message, Exception cause)
            : base(message, cause)
        {
        }

        public void AddValidationError(string message)
        {
            validationErrors.Add(message);
        }

        public override string ToString()
        {
            String result = base.Message;
            foreach (string validationError in validationErrors)
            {
                result += " '" + validationError + "'";
            }
            return result;
        }
    }
}
