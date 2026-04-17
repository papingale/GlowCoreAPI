using GlowCoreJsonQuery.Query.Operators;

namespace GlowCoreJsonQuery.Query.Values
{
    public class StringValue : IOperatorOrValue, IValue
    {
        public StringValue() { }

        public StringValue(string value)
        {
            Value = value;
        }

        public string Value { get; set; }

        public object GetValue()
        {
            return Value;
        }
    }
}