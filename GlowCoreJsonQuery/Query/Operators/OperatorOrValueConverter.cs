using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Operators.OrdinalOperators;
using GlowCoreJsonQuery.Query.Operators.StringOperators;
using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace GlowCoreJsonQuery.Query.Operators
{
    public class OperatorOrValueConverter : JsonConverter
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
            else if (reader.TokenType == JsonToken.Boolean )
            {
                JToken token = JToken.ReadFrom(reader);
                bool value = token.Value<bool>();
                operatorOrValue = new BooleanValue(value);
            }
            else if (reader.TokenType == JsonToken.Integer)
            {
                JToken token = JToken.ReadFrom(reader);
                long value = token.Value<long>();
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

                JToken equals = jsonObject["$eq"];
                JToken lessThan = jsonObject["$lt"];
                JToken lessThanOrEqual = jsonObject["$lte"];
                JToken greaterThan = jsonObject["$gt"];
                JToken greaterThanOrEqual = jsonObject["$gte"];
                JToken inOperator = jsonObject["$in"];
                JToken ninOperator = jsonObject["$nin"];
                JToken andOperator = jsonObject["$and"];
                JToken orOperator = jsonObject["$or"];
                JToken notOperator = jsonObject["$not"];
                JToken dateOperator = jsonObject["$date"];
                JToken likeOperator = jsonObject["$regex"];
                JToken editDistOperator = jsonObject["$edit"];

                if (equals != null)
                {
                    operatorOrValue = new EqualityOperator();
                }
                else if (lessThan != null)
                {
                    operatorOrValue = new LessThanOperator();
                }
                else if (lessThanOrEqual != null)
                {
                    operatorOrValue = new LessThanOrEqualOperator();
                }
                else if (greaterThan != null)
                {
                    operatorOrValue = new GreaterThanOperator();
                }
                else if (greaterThanOrEqual != null)
                {
                    operatorOrValue = new GreaterThanOrEqualOperator();
                }
                else if (andOperator != null)
                {
                    operatorOrValue = new AndOperator();
                }
                else if (orOperator != null)
                {
                    operatorOrValue = new OrOperator();
                }
                else if (notOperator != null)
                {
                    operatorOrValue = new NotOperator();
                }
                else if (inOperator != null)
                {
                    operatorOrValue = new InOperator();
                }
                else if (ninOperator != null)
                {
                    operatorOrValue = new NotInOperator();
                }
                else if (dateOperator != null)
                {
                    operatorOrValue = new DateValue();
                }
                else if (likeOperator != null)
                {
                    operatorOrValue = new LikeOperator();
                }
                else if (editDistOperator != null)
                {
                    operatorOrValue = new EditDistanceOperator();
                    serializer.Populate(editDistOperator.CreateReader(), operatorOrValue);
                }
                else
                {
                    throw new JsonReadException("JSON structure invalid.");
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