using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Globalization;

namespace GlowCoreAPI.Shared.Contracts
{
    public class DateOnlyJsonConverter : IsoDateTimeConverter
    {

        const string FORMAT_STRING = "yyyy-MM-ddZ";

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(DateTime);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {

            try
            {
                return DateTime.ParseExact((string)reader.Value, FORMAT_STRING, CultureInfo.InvariantCulture).ToUniversalTime();
            }
            catch
            {
                return base.ReadJson(reader, objectType, existingValue, serializer);
            }

        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime dateTime)
            {
                writer.WriteValue(dateTime.ToString(FORMAT_STRING));
            }
        }
    }
}
