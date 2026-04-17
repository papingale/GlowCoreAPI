using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace GlowCoreJsonQuery.Exceptions
{
    [Serializable]
    public class QueryBuildingException : Exception
    {
        public QueryBuildingException()
        {
        }

        public QueryBuildingException(string message) : base(message)
        {
        }

        public QueryBuildingException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected QueryBuildingException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
