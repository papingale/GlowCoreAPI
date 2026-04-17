namespace GlowCoreAPI.Domain.Exceptions
{
    public class FieldNameInvalidException: Exception
    {
        public FieldNameInvalidException(string fieldName)
           : base("The field name   "
                   + fieldName + " does not exist.")
        {
            this.Data["fieldName"] = fieldName;
        }
    }
}
