using GlowCoreJsonQuery.Query.Operators;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Globalization;

namespace GlowCoreJsonQuery.Query.Values
{
    public class DateValue : IOperatorOrValue, IOrdinalValue, IValue
    {

        public DateValue() { }

        public DateValue(string dateString)
        {
            Date = DateTime.Parse(dateString, DateTimeFormatInfo.InvariantInfo);
        }
        
        public DateValue(DateTime date)
        {
            Date = date;
        }

        [JsonProperty("$date")]
        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime Date { get; set; }

        public object GetValue()
        {
            return Date;
        }
    }
}