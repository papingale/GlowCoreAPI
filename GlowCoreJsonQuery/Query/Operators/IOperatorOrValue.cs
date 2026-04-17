using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators
{
    [JsonConverter(typeof(OperatorOrValueConverter))]
    public interface IOperatorOrValue
    {
    }
}