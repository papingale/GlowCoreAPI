
using System.Collections;

namespace GlowCoreAPI.Domain.Exceptions
{
    public class ForeignKeyException : Exception
    {
        private readonly InvalidForeignKeyCollector foreignKeys;

        public override string Message => this.ToString();

        public override IDictionary Data => this.foreignKeys;

        public ForeignKeyException(InvalidForeignKeyCollector collector)
        {
            this.foreignKeys = collector;
        }

        public override string ToString()
        {
            string _string = "Invalid foreign keys for object " + foreignKeys.MainClass + ". The following referenced entities do not exist: ";

            foreach (KeyValuePair<string, object> foreignKey in foreignKeys)
            {
                _string += foreignKey.Key + " with primary key " + foreignKey.Value + ", ";
            }

            return _string;
        }

    }
}
