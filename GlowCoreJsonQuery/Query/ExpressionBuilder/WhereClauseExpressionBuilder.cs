using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace GlowCoreJsonQuery.ExpressionBuilder
{
    public class WhereExpressionBuilder<T>
    {

        private readonly DefaultOperatorExpressionBuilder defaultBuilder;
        private readonly StringExpressionBuilder stringExpressionBuilder;
        private readonly OrdinalExpressionBuilder ordinalExpressionBuilder;
        private readonly ParameterExpression parameter;

        public WhereExpressionBuilder(ParameterExpression parameter)
        {
            this.defaultBuilder = new DefaultOperatorExpressionBuilder();
            this.stringExpressionBuilder = new StringExpressionBuilder();
            this.ordinalExpressionBuilder = new OrdinalExpressionBuilder();
            this.parameter = parameter;
        }

        public Expression BuildExpressionForQueryModel(IQueryModel queryModel)
        {
            try
            {
                if (queryModel.GetType() == typeof(FieldQuery))
                {
                    return BuildExpressionForFieldQueryModel(queryModel);
                }
                else if (queryModel.GetType() == typeof(AndQueryModel))
                {
                    return BuildExpressionForAndModel(queryModel);
                }
                else if (queryModel.GetType() == typeof(OrQueryModel))
                {
                    return BuildExpressionForOrModel(queryModel);
                }

                return Expression.Constant(true);
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for query model failed", e);
            }

        }

        private Expression BuildExpressionForFieldQueryModel(IQueryModel queryModel)
        {
            try
            {
                FieldQuery fieldQuery = (FieldQuery)queryModel;
                MemberExpression fieldExpression = GetMemberExpression(parameter, fieldQuery.FieldName);

                return BuildExpressionUsingDedicatedExpressionBuilder(fieldQuery.FieldOperator, fieldExpression, fieldQuery);
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for field query model failed", e);
            }
        }

        private MemberExpression GetMemberExpression(Expression param, string propertyName)
        {
            if (propertyName.Contains("."))
            {
                int index = propertyName.IndexOf(".");
                var subParam = Expression.Property(param, propertyName.Substring(0, index));
                return GetMemberExpression(subParam, propertyName.Substring(index + 1));
            }

            return Expression.Property(param, propertyName);
        }

        private Expression BuildExpressionForAndModel(IQueryModel queryModel)
        {
            try
            {
                Expression tmpExpression = null;
                List<IQueryModel> subQueries = ((AndQueryModel)queryModel).And;
                foreach (IQueryModel subQuery in subQueries)
                {
                    Expression subExpression = BuildExpressionForQueryModel(subQuery);

                    if (tmpExpression == null)
                    {
                        tmpExpression = subExpression;
                    }
                    else
                    {
                        tmpExpression = Expression.AndAlso(tmpExpression, subExpression);
                    }

                }
                return tmpExpression;
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for and query model failed", e);
            }
        }

        private Expression BuildExpressionForOrModel(IQueryModel queryModel)
        {
            try
            {
                Expression tmpExpression = null;
                List<IQueryModel> fieldQueries = ((OrQueryModel)queryModel).Or;
                foreach (IQueryModel subQuery in fieldQueries)
                {
                    Expression subExpression = BuildExpressionForQueryModel(subQuery);

                    if (tmpExpression == null)
                    {
                        tmpExpression = subExpression;
                    }
                    else
                    {
                        tmpExpression = Expression.OrElse(tmpExpression, subExpression);
                    }

                }
                return tmpExpression;
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for or query model failed", e);
            }
        }

        private Expression BuildExpressionUsingDedicatedExpressionBuilder(IOperatorOrValue fieldOperator, MemberExpression memberExpression, FieldQuery fieldQuery)
        {

            switch (fieldQuery.DataType)
            {
                case DataType.STRING:
                    return stringExpressionBuilder.BuildExpressionForOperator(fieldOperator, memberExpression, fieldQuery);
                case DataType.INTEGER:
                case DataType.FLOAT:
                case DataType.DATETIME:
                    return ordinalExpressionBuilder.BuildExpressionForOperator(fieldOperator, memberExpression, fieldQuery);
                default:
                    return defaultBuilder.BuildExpressionForOperator(fieldOperator, memberExpression, fieldQuery);
            }
        }


    }
}