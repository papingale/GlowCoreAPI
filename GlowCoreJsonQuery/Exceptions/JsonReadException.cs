using System;
using System.Collections.Generic;
using System.Text;

namespace GlowCoreJsonQuery.Exceptions
{
    public class JsonReadException : Exception
    {

        public JsonReadException(string message)
            : base(message) { }

        public JsonReadException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
