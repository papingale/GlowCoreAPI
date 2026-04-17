using GlowCoreJsonQuery.Query.Operators;

namespace GlowCoreJsonQuery.Query.Values
{
    public class BooleanValue : IOperatorOrValue, IValue
    {
        public BooleanValue() { }

        public BooleanValue(bool? value)
        {
            Value = value;
        }

        public bool? Value { get; set; }

        public object GetValue()
        {
            return Value;
        }
    }
}