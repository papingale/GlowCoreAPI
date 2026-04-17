

using GlowCoreJsonQuery.Query.Operators;

namespace GlowCoreJsonQuery.Query.Values
{
    public class IntegerValue : IOperatorOrValue, IOrdinalValue, IValue
    {
        public IntegerValue() { }

        public IntegerValue(long? value)
        {
            Value = value;
        }

        public long? Value { get; set; }

        public object GetValue()
        {
            return Value;
        }
    }
}