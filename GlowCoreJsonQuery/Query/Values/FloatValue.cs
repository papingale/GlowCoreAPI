

using GlowCoreJsonQuery.Query.Operators;

namespace GlowCoreJsonQuery.Query.Values
{
    public class FloatValue : IOperatorOrValue, IOrdinalValue, IValue
    {
        public FloatValue() { }

        public FloatValue(float? value)
        {
            Value = value;
        }

        public float? Value { get; set; }

        public object GetValue()
        {
            return Value;
        }
    }
}