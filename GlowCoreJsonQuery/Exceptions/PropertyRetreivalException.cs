using System;
using System.Collections.Generic;
using System.Text;

namespace GlowCoreJsonQuery.Exceptions
{
    public class PropertyRetreivalException : Exception
    {
        public static PropertyRetreivalException ForProperty(string propertyName)
        {
            return new PropertyRetreivalException("You are requesting a query on '" + propertyName + "', which " +
                    "appears not to be a property.");
        }

        private PropertyRetreivalException(string message)
            : base(message)
        {
        }

        public PropertyRetreivalException WithValidProperties(string validProperties)
        {
            return new PropertyRetreivalException(this.Message + " Valid properties are: " + validProperties);
        }
    }
}
