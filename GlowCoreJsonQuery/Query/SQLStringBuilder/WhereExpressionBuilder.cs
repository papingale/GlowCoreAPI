
using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    public class WhereExpressionBuilder
    {
        private readonly DefaultOperatorExpressionBuilder defaultBuilder;
        private readonly OrdinalExpressionBuilder ordinalExpressionBuilder;
        private readonly StringExpressionBuilder stringExpressionBuilder;


        public WhereExpressionBuilder(IFieldMapper fieldMapper)
        {
            this.defaultBuilder = new DefaultOperatorExpressionBuilder(fieldMapper);
            this.ordinalExpressionBuilder = new OrdinalExpressionBuilder(fieldMapper);
            this.stringExpressionBuilder = new StringExpressionBuilder(fieldMapper);
        }

        public WhereExpression BuildExpressionForQueryModel(IQueryModel queryModel)
        {
            try
            {
                WhereExpression root = new WhereExpression();
                return BuildExpressionForQueryModel(queryModel, root);
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for query model failed", e);
            }
        }

        private WhereExpression BuildExpressionForQueryModel(IQueryModel queryModel, WhereExpression whereExpression)
        {
            if (queryModel.GetType() == typeof(FieldQuery))
            {
                return BuildExpressionForFieldQueryModel(queryModel, whereExpression);
            }
            else if (queryModel.GetType() == typeof(AndQueryModel))
            {
                return BuildExpressionForAndModel(queryModel, whereExpression);
            }
            else if (queryModel.GetType() == typeof(OrQueryModel))
            {
                return BuildExpressionForOrModel(queryModel, whereExpression);
            }

            return whereExpression;
        }
        private WhereExpression BuildExpressionForFieldQueryModel(IQueryModel queryModel, WhereExpression whereExpression)
        {
            try
            {
                FieldQuery fieldQuery = (FieldQuery)queryModel;
                return BuildExpressionUsingDedicatedExpressionBuilder(fieldQuery.FieldOperator, whereExpression, fieldQuery);
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for field query model failed", e);
            }
        }


        private WhereExpression BuildExpressionForAndModel(IQueryModel queryModel, WhereExpression whereExpression)
        {
            try
            {
                WhereExpression tmpExpression = new WhereExpression(whereExpression.Position);
                List<IQueryModel> subQueries = ((AndQueryModel)queryModel).And;
                foreach (IQueryModel subQuery in subQueries)
                {
                    WhereExpression subExpression = BuildExpressionForQueryModel(subQuery, tmpExpression);

                    if (tmpExpression == null)
                    {
                        tmpExpression = subExpression;
                    }
                    else
                    {
                        tmpExpression = WhereExpression.AndAlso(tmpExpression, subExpression);
                    }

                }
                return tmpExpression.WithParentheses();
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for and query model failed", e);
            }
        }

        private WhereExpression BuildExpressionForOrModel(IQueryModel queryModel, WhereExpression whereExpression)
        {
            try
            {
                WhereExpression tmpExpression = new WhereExpression(whereExpression.Position);
                List<IQueryModel> fieldQueries = ((OrQueryModel)queryModel).Or;
                foreach (IQueryModel subQuery in fieldQueries)
                {
                    WhereExpression subExpression = BuildExpressionForQueryModel(subQuery, tmpExpression);

                    if (tmpExpression == null)
                    {
                        tmpExpression = subExpression;
                    }
                    else
                    {
                        tmpExpression = WhereExpression.OrElse(tmpExpression, subExpression);
                    }

                }
                return tmpExpression.WithParentheses();
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Build expression for or query model failed", e);
            }
        }

        private WhereExpression BuildExpressionUsingDedicatedExpressionBuilder(IOperatorOrValue fieldOperator, WhereExpression memberExpression, FieldQuery fieldQuery)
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