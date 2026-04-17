namespace GlowCoreAPI.Domain.Exceptions
{
    public class DuplicatePrimaryKeyException : Exception
    {
        public static readonly string PK_ENTRY = "primaryKeyValue";

        public DuplicatePrimaryKeyException(object primaryKeyValue)
            : base("The record cannot be newly created. A record with the same primary key ("
                        + primaryKeyValue + ") already exists.")
        {
            this.Data[PK_ENTRY] = primaryKeyValue.ToString();
        }

    }
}
