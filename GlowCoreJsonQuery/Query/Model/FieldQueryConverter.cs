using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Operators.OrdinalOperators;
using GlowCoreJsonQuery.Query.Operators.StringOperators;
using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.Model
{
    public class FieldQueryConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(FieldQuery);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject jObject = JObject.Load(reader);
            JProperty jProperty = (JProperty)jObject.First;

            FieldQuery fieldQuery = new FieldQuery()
            {
                FieldName = jProperty.Name,
                FieldOperator = jObject.GetValue(jProperty.Name).ToObject<IOperatorOrValue>()
            };

            fieldQuery = InsertEqualityRelationIfNeeded(fieldQuery);

            return fieldQuery;
        }

        private FieldQuery InsertEqualityRelationIfNeeded(FieldQuery fieldQuery)
        {
            if (fieldQuery.FieldOperator is IValue)
            {
                fieldQuery.FieldOperator = new EqualityOperator()
                {
                    IsEqual = fieldQuery.FieldOperator
                };
            }
            return fieldQuery;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (!(value is FieldQuery))
            {
                throw new InvalidOperationException("Use default serialization for '" + value.GetType().FullName + "'");
            }
            FieldQuery fieldQuery = (FieldQuery)value;
            writer.WriteStartObject();
            writer.WritePropertyName(fieldQuery.FieldName);
            Write(writer, fieldQuery.FieldOperator);
            writer.WriteEndObject();
        }

        private void Write(JsonWriter writer, IOperatorOrValue operatorOrValue)
        {
            if (operatorOrValue is IValue ivalue)
            {
                Write(writer, ivalue);
            }
            else if (operatorOrValue is EqualityOperator equalityOperator)
            {
                IValue value = (IValue)equalityOperator.IsEqual;
                if (value is DateValue)
                {
                    Write(writer, value);
                }
                else
                {
                    //                    Write(writer, value);
                    writer.WriteStartObject();
                    writer.WritePropertyName("$eq");
                    Write(writer, value);
                    writer.WriteEndObject();
                }

            }
            else if (operatorOrValue is NotOperator notOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$not");
                Write(writer, notOperator.Not);
                writer.WriteEndObject();

            }
            else if (operatorOrValue is AndOperator andOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$and");
                List<IOperatorOrValue> values = andOperator.ListOfValues;
                writer.WriteStartArray();
                foreach (IOperatorOrValue value in values)
                {
                    Write(writer, value);
                }
                writer.WriteEndArray();
                writer.WriteEndObject();
            }
            else if (operatorOrValue is OrOperator orOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$or");
                List<IOperatorOrValue> values = orOperator.ListOfValues;
                writer.WriteStartArray();
                foreach (IOperatorOrValue value in values)
                {
                    Write(writer, value);
                }
                writer.WriteEndArray();
                writer.WriteEndObject();
            }
            else if (operatorOrValue is InOperator inOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$in");
                List<IValue> values = inOperator.In;
                writer.WriteStartArray();
                foreach (IValue value in values)
                {
                    Write(writer, value);
                }
                writer.WriteEndArray();
                writer.WriteEndObject();
            }
            else if (operatorOrValue is NotInOperator ninOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$nin");
                List<IValue> values = ninOperator.NotIn;
                writer.WriteStartArray();
                foreach (IValue value in values)
                {
                    Write(writer, value);
                }
                writer.WriteEndArray();
                writer.WriteEndObject();
            }
            else if (operatorOrValue is GreaterThanOperator greaterThanOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$gt");
                IValue value = greaterThanOperator.GreaterThan;
                Write(writer, value);
                writer.WriteEndObject();
            }
            else if (operatorOrValue is LessThanOperator lessThanOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$lt");
                IValue value = lessThanOperator.LessThan;
                Write(writer, value);
                writer.WriteEndObject();
            }
            else if (operatorOrValue is GreaterThanOrEqualOperator greaterThanOrEqualOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$gte");
                IValue value = greaterThanOrEqualOperator.GreaterThanOrEqual;
                Write(writer, value);
                writer.WriteEndObject();
            }
            else if (operatorOrValue is LessThanOrEqualOperator lessThanOrEqualOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$lte");
                IValue value = lessThanOrEqualOperator.LessThanOrEqual;
                Write(writer, value);
                writer.WriteEndObject();
            }
            else if (operatorOrValue is EditDistanceOperator editDistanceOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$edit");
                writer.WriteStartObject();
                writer.WritePropertyName("$value");
                writer.WriteValue(editDistanceOperator.Value);
                writer.WritePropertyName("$max");
                writer.WriteValue(editDistanceOperator.MaximumDistance);
                writer.WriteEndObject();
                writer.WriteEndObject();
            }
            else if (operatorOrValue is LikeOperator likeOperator)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("$regex");
                writer.WriteValue(likeOperator.Like);
                writer.WriteEndObject();
            }
        }

        private void Write(JsonWriter writer, IValue value)
        {
            if (value is DateValue dateValue)
            {
                TimeSpan timeSpan = dateValue.Date.TimeOfDay;
                string format = timeSpan.Equals(TimeSpan.Zero) ? "yyyy-MM-ddZ" : "yyyy-MM-ddTHH:mm:ssZ";
                writer.WriteStartObject();
                writer.WritePropertyName("$date");
                writer.WriteValue(dateValue.Date.ToString(format));
                writer.WriteEndObject();
            }
            else
            {
                writer.WriteValue(value.GetValue());
            }
        }
    }
}