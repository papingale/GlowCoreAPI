using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Operators;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace GlowCoreJsonQuery.Query.Values
{
    public class ValueConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(IOperatorOrValue);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            IOperatorOrValue operatorOrValue;
            
            if (reader.TokenType == JsonToken.Null)
            {
                operatorOrValue = new NullValue();
            }
            else if (reader.TokenType == JsonToken.Boolean)
            {
                JToken token = JToken.ReadFrom(reader);
                bool value = token.Value<bool>();
                operatorOrValue = new BooleanValue(value);
            }
            else if (reader.TokenType == JsonToken.Integer)
            {
                JToken token = JToken.ReadFrom(reader);
                int value = token.Value<int>();
                operatorOrValue = new IntegerValue(value);
            }
            else if (reader.TokenType == JsonToken.Float)
            {
                JToken token = JToken.ReadFrom(reader);
                float value = token.Value<float>();
                operatorOrValue = new FloatValue(value);
            }
            else if (reader.TokenType == JsonToken.String)
            {
                JToken token = JToken.ReadFrom(reader);
                string value = token.Value<string>();
                operatorOrValue = new StringValue()
                {
                    Value = value
                };
            }
            else
            {
                JObject jsonObject = JObject.Load(reader);
                JToken dateOperator = jsonObject["$date"];
                                    
                if (dateOperator != null)
                {
                    operatorOrValue = new DateValue();
                }
                else
                {
                    throw new JsonReadException("Value type unexpected.");
                }

                serializer.Populate(jsonObject.CreateReader(), operatorOrValue);
            }


            return operatorOrValue;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new InvalidOperationException("Use default serialization.");
        }
    }
}