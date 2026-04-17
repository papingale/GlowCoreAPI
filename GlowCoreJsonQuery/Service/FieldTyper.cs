using GlowCoreJsonQuery.Exceptions;
using System.Reflection;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Helper;

namespace GlowCoreJsonQuery.Service
{
 

    public class FieldTyper<T>
    {
        private readonly PropertyInfoRetreiver propertyInfoRetreiver = new();

        public IQueryModel AddTypesToModel(IQueryModel model)
        {
            switch (model)
            {
                case EmptyQueryModel:
                    // No fields → do nothing
                    break;

                case FieldQuery query:
                    query.DataType = GetTypeOfProperty(query.FieldName);
                    break;

                case AndQueryModel andQuery:
                    for (int i = 0; i < andQuery.And.Count; i++)
                    {
                        andQuery.And[i] = AddTypesToModel(andQuery.And[i]);
                    }
                    break;

                case OrQueryModel orQuery:
                    for (int i = 0; i < orQuery.Or.Count; i++)
                    {
                        orQuery.Or[i] = AddTypesToModel(orQuery.Or[i]);
                    }
                    break;

                default:
                    throw new QueryBuildingException(
                        "The query model given to FieldTyper is not one of the expected types.");
            }

            return model;
        }

        //public DataType GetTypeOfProperty(string propertyName)
        //{
        //    try
        //    {
        //        PropertyPath propertyPath = PropertyPath.Of(propertyName);
        //        Type propertyType = typeof(T);

        //        while (true)
        //        {
        //            Type nextPropertyType =
        //                propertyInfoRetreiver.GetPropertyTypeOf(propertyType, propertyPath.Head);

        //            if (propertyPath.Tail == null)
        //            {
        //                return GetTypeOfProperty(propertyType, propertyPath.Head);
        //            }

        //            propertyType = nextPropertyType;
        //            propertyPath = propertyPath.Tail;
        //        }
        //    }
        //    catch (PropertyRetreivalException e)
        //    {
        //        throw new QueryBuildingException(e.Message);
        //    }
        //}

        public DataType GetTypeOfProperty(string propertyName)
        {
            try
            {
                PropertyPath propertyPath = PropertyPath.Of(propertyName);
                Type currentType = typeof(T);

                while (true)
                {
                    Type nextPropertyType = propertyInfoRetreiver.GetPropertyTypeOf(currentType, propertyPath.Head);

                    // Last part of the property path → determine the data type
                    if (propertyPath.Tail == null)
                    {
                        return GetTypeOfProperty(currentType, propertyPath.Head);
                    }

                    // Continue deeper into the nested property path
                    currentType = nextPropertyType;
                    propertyPath = propertyPath.Tail;
                }
            }
            catch (PropertyRetreivalException e)
            {
                throw new QueryBuildingException(e.Message);
            }
        }

        private DataType GetTypeOfProperty(Type theType, string propertyName)
        {
            PropertyInfo propertyInfo = propertyInfoRetreiver.GetPropertyInfoOf(theType, propertyName);
            Type propertyType = propertyInfo.PropertyType;

            if (propertyType == typeof(string)) return DataType.STRING;

            if (propertyType == typeof(int) || propertyType == typeof(int?)) return DataType.INTEGER;
            if (propertyType == typeof(short) || propertyType == typeof(short?)) return DataType.INTEGER;
            if (propertyType == typeof(long) || propertyType == typeof(long?)) return DataType.INTEGER;
            if (propertyType == typeof(byte) || propertyType == typeof(byte?)) return DataType.INTEGER;

            if (propertyType == typeof(bool) || propertyType == typeof(bool?)) return DataType.BOOL;

            if (propertyType == typeof(DateTime) || propertyType == typeof(DateTime?)) return DataType.DATETIME;

            if (propertyType == typeof(float) || propertyType == typeof(float?)) return DataType.FLOAT;
            if (propertyType == typeof(double) || propertyType == typeof(double?)) return DataType.FLOAT;
            if (propertyType == typeof(decimal) || propertyType == typeof(decimal?)) return DataType.FLOAT;

            throw new QueryBuildingException(
                $"Property '{propertyName}' has unsupported type '{propertyType}'.");
        }
    }
}
