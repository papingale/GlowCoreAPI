using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace GlowCoreJsonQuery.Helper
{    

    public static class JsonModeler
    {
        public static IQueryModel DeserializeQueryModel(string q)
        {
            try
            {
                return JsonConvert.DeserializeObject<IQueryModel>(q)
                    ?? throw new JsonReadException("Query model deserialized to null.");
            }
            catch (JsonReaderException e)
            {
                throw new JsonReadException(
                    "Deserialization of query model failed. Please check the structure of the JSON input.",
                    e
                );
            }
        }

        public static SortModel DeserializeSortModel(string s)
        {
            try
            {
                return JsonConvert.DeserializeObject<SortModel>(s)
                    ?? throw new JsonReadException("Sort model deserialized to null.");
            }
            catch (JsonReaderException e)
            {
                throw new JsonReadException(
                    "Deserialization of sort model failed. Please check the structure of the JSON input.",
                    e
                );
            }
        }
    }

}
