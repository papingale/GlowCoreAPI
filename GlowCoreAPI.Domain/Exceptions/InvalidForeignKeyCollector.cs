

namespace GlowCoreAPI.Domain.Exceptions
{
    public class InvalidForeignKeyCollector : Dictionary<string, object>
    {
        public InvalidForeignKeyCollector(string mainClass)
        {
            this.MainClass = mainClass;
        }

        public InvalidForeignKeyCollector(string mainClass, ResourceNotFoundException e)
        {
            this.MainClass = mainClass;
            this.Add(e);
        }

        public string MainClass { get; }

        public void Add(ResourceNotFoundException e)
        {
            try
            {
                this.Add(e.Data[ResourceNotFoundException.NAME_KEY].ToString(), e.Data[ResourceNotFoundException.PRIMARY_KEY].ToString());
            }
            catch (NullReferenceException ex)
            {
                this.Add("NullReferenceException", ex.Message);
            }


        }

        public bool IsEmpty()
        {
            return (base.Count == 0);
        }

    }
}