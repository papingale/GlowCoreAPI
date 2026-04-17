using GlowCoreJsonQuery.Query.Operators;

namespace GlowCoreJsonQuery.Query.Values
{
    public class NullValue : IOperatorOrValue, IValue
    {
        public NullValue() { }

        public object GetValue()
        {
            return null;
        }
    }
}