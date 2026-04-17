namespace GlowCoreAPI.Domain.Exceptions
{
    public class ResourceNotFoundException : Exception
    {

        public static readonly string NAME_KEY = "Name";
        public static readonly string PRIMARY_KEY = "PrimaryKey";


        [Obsolete("Improve exception message by adding the name and primary key of the resource that was not found.")]
        public ResourceNotFoundException()
            : base("Resource not found")
        {
            this.Data.Add(NAME_KEY, "unknown");
            this.Data.Add(PRIMARY_KEY, "unknown");
        }

        [Obsolete("Improve exception message by adding the name and primary key of the resource that was not found.")]
        public ResourceNotFoundException(Exception cause)
            : base("Resource not found", cause)
        {
            this.Data.Add(NAME_KEY, "unknown");
            this.Data.Add(PRIMARY_KEY, "unknown");
        }

        public ResourceNotFoundException(string name, string pk)
            : base("Could not find resource " + name + " with primary key " + pk)
        {
            this.Data.Add(NAME_KEY, name);
            this.Data.Add(PRIMARY_KEY, pk);
        }

        public ResourceNotFoundException(string name, string pk, Exception cause)
            : base("Could not find resource " + name + " with primary key " + pk, cause)
        {
            this.Data.Add(NAME_KEY, name);
            this.Data.Add(PRIMARY_KEY, pk);
        }

    }


}
