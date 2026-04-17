using GlowCoreJsonQuery.Query.Operators;
using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Values
{
    [JsonConverter(typeof(OperatorOrValueConverter))]

    public interface IValue
    {
        object GetValue();
    }
}
