using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.Model
{
    public class QueryModelConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(IQueryModel);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject jsonObject = JObject.Load(reader);
            JToken andOperator = jsonObject["$and"];
            JToken orOperator = jsonObject["$or"];

            if ((andOperator != null) && (orOperator != null))
            {
                throw new JsonReaderException("A query may not have both an \"and\" and \"or\" operators at the top level.");
            }
            else if (andOperator != null)
            {
                AndQueryModel queryModel = new AndQueryModel();
                queryModel.And = andOperator.ToObject<List<IQueryModel>>();
                return queryModel;
            }
            else if (orOperator != null)
            {
                OrQueryModel queryModel = new OrQueryModel();
                queryModel.Or = orOperator.ToObject<List<IQueryModel>>();
                return queryModel;
            }
            else if (jsonObject == null || jsonObject.Count == 0)
            {
                return new EmptyQueryModel();
            }
            else {
                FieldQuery queryModel = jsonObject.ToObject<FieldQuery>();
                return queryModel;
            }         
            
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (!(value is IQueryModel))
            {
                throw new InvalidOperationException("Use default serialization for '" + value.GetType().FullName + "'");
            }
            Write(writer, (IQueryModel)value);
        }

        private void Write(JsonWriter writer, IQueryModel queryModel)
        {
            writer.WriteStartObject();
            if (queryModel is AndQueryModel andQueryModel)
            {
                WriteNested(writer, "$and", andQueryModel.And);
            }
            else if (queryModel is OrQueryModel orQueryModel)
            {
                WriteNested(writer, "$or", orQueryModel.Or);
            }
            writer.WriteEndObject();
        }

        private void WriteNested(JsonWriter writer, string kindOfModel, List<IQueryModel> queryModels)
        {
            writer.WritePropertyName(kindOfModel);
            writer.WriteStartArray();
            foreach (IQueryModel model in queryModels)
            {
                writer.WriteRawValue(JsonConvert.SerializeObject(model));
            }
            writer.WriteEndArray();
        }
    }
}