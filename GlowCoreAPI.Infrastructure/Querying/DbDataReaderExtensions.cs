using System.Data.Common;

namespace GlowCoreAPI.Infrastructure.Querying
{
    public static class DbDataReaderExtensions
    {
        public static bool HasColumn(this DbDataReader reader, string name)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }

}
