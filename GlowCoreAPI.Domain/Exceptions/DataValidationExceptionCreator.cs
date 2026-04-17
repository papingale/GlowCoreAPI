namespace GlowCoreAPI.Domain.Exceptions
{
    using System.ComponentModel.DataAnnotations;

    public static class DataValidationExceptionCreator
    {
        public static DataValidationException From(ValidationException e)
        {
            var ex = new DataValidationException("Data validation failed.", e);
            ex.AddValidationError(e.Message);
            return ex;
        }
    }
}
