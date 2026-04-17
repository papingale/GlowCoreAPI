using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.SQLStringBuilder;
using GlowCoreJsonQuery.Query.Values;
using System;
using System.Collections.Generic;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using System.Linq;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    class DefaultOperatorExpressionBuilder
    {
        protected IFieldMapper FieldMapper { get; private set; }

        public DefaultOperatorExpressionBuilder(IFieldMapper fieldMapper)
        {
            this.FieldMapper = fieldMapper;
        }

        public virtual WhereExpression BuildExpressionForOperator(IOperatorOrValue operatorOrValue, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            if (operatorOrValue is AndOperator andOperator)
            {
                return BuildExpressionForAndOperator(andOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is OrOperator orOperator)
            {
                return BuildExpressionForOrOperator(orOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is EqualityOperator equalityOperator)
            {
                return BuildExpressionForEqualityOperator(equalityOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is NotOperator notOperator)
            {
                return BuildExpressionForNotOperator(notOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is InOperator inOperator)
            {
                return BuildExpressionForInOperator(inOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is NotInOperator ninOperator)
            {
                return BuildExpressionForNotInOperator(ninOperator, whereExpression, fieldQuery);
            }
            else
            {
                throw new QueryBuildingException("Operator type was not taken care of. This should not have happened.");
            }
        }

        internal virtual WhereExpression BuildExpressionForEqualityOperator(EqualityOperator equalityOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            IValue value = (IValue)equalityOperator.IsEqual;
            if (value is NullValue)
            {
                return BuildExpressionForOperator(value, WhereExpressionOperatorSqlTemplate.ISNULL, whereExpression, fieldQuery);
            }
            return BuildExpressionForOperator(value, WhereExpressionOperatorSqlTemplate.EQUALS, whereExpression, fieldQuery);
        }

        internal virtual WhereExpression BuildExpressionForNotOperator(NotOperator notOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            IValue value = (IValue)notOperator.Not;
            if (value is NullValue)
            {
                return BuildExpressionForOperator(value, WhereExpressionOperatorSqlTemplate.ISNOTNULL, whereExpression, fieldQuery);
            }
            return BuildExpressionForOperator(value, WhereExpressionOperatorSqlTemplate.NOTEQUALS, whereExpression, fieldQuery);
        }

        internal WhereExpression BuildExpressionForAndOperator(AndOperator andOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            List<IOperatorOrValue> list = andOperator.ListOfValues;

            if (list.Count == 0)
            {
                throw new QueryBuildingException("An $and operation may never be empty.");
            }

            WhereExpression tmp = new WhereExpression(whereExpression.Position);
            foreach (IOperatorOrValue item in list)
            {
                tmp = WhereExpression.AndAlso(tmp, BuildExpressionForOperator(item, whereExpression, fieldQuery));
            }

            return tmp;
        }

        internal WhereExpression BuildExpressionForOrOperator(OrOperator orOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            List<IOperatorOrValue> list = orOperator.ListOfValues;

            if (list.Count == 0)
            {
                throw new QueryBuildingException("An $or operation may never be empty.");
            }

            WhereExpression tmp = new WhereExpression(whereExpression.Position);
            foreach (IOperatorOrValue item in list)
            {
                tmp = WhereExpression.OrElse(tmp, BuildExpressionForOperator(item, whereExpression, fieldQuery));
            }

            return tmp;
        }

        internal virtual WhereExpression BuildExpressionForInOperator(InOperator inOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            WhereExpression tmp = new WhereExpression(whereExpression.Position);
            foreach (IValue item in inOperator.In)
            {
                WhereExpression itemExpression = BuildExpressionForOperator(item, WhereExpressionOperatorSqlTemplate.EQUALS, tmp, fieldQuery);
                tmp = WhereExpression.Or(tmp, itemExpression);
            }

            return tmp.WithParentheses();
        }

        internal WhereExpression BuildExpressionForNotInOperator(NotInOperator ninOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            WhereExpression tmp = new WhereExpression(whereExpression.Position);
            foreach (IValue item in ninOperator.NotIn)
            {
                WhereExpression itemExpression = BuildExpressionForOperator(item, WhereExpressionOperatorSqlTemplate.NOTEQUALS, tmp, fieldQuery);
                tmp = WhereExpression.And(tmp, itemExpression);
            }

            return tmp.WithParentheses();
        }


        internal virtual WhereExpression BuildExpressionForOperator(IValue value, string theOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            string dbField;
            object dbValue;
            switch (fieldQuery.DataType)
            {
                case DataType.STRING:
                    (dbField, dbValue) = FieldMapper.GetMappedFieldAndValue(fieldQuery.FieldName, (string)value.GetValue());
                    break;
                case DataType.INTEGER:
                    (dbField, dbValue) = FieldMapper.GetMappedFieldAndValue(fieldQuery.FieldName, (long?)value.GetValue());
                    break;
                case DataType.FLOAT:
                    (dbField, dbValue) = FieldMapper.GetMappedFieldAndValue(fieldQuery.FieldName, (float?)value.GetValue());
                    break;
                case DataType.DATETIME:
                    (dbField, dbValue) = FieldMapper.GetMappedFieldAndValue(fieldQuery.FieldName, (DateTime?)value.GetValue());
                    break;
                case DataType.BOOL:
                    (dbField, dbValue) = FieldMapper.GetMappedFieldAndValue(fieldQuery.FieldName, (bool?)value.GetValue());
                    break;
                default:
                    throw new Exception(string.Format("Field- and Type-Mapping for data type {0} is not defined", fieldQuery.DataType));
            }

            List<DbParameter> dbParameters = new List<DbParameter>();
            if (WhereExpressionOperatorSqlTemplate.HasParameter(theOperator))
            {
                string parameterName = string.Format(@"@{0}_{1}", fieldQuery.FieldName, whereExpression.Position);
                dbParameters.Add(new SqlParameter(parameterName, dbValue));
            }
            
            return new WhereExpression(string.Format(theOperator, dbField, dbParameters.Select(p => p.ParameterName).FirstOrDefault()), dbParameters, whereExpression.Position);
        }
    }
}
