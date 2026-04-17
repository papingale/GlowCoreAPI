using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Operators.StringOperators;
using GlowCoreJsonQuery.Query.Values;
using System.Collections.Generic;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    class StringExpressionBuilder : DefaultOperatorExpressionBuilder
    {
        public StringExpressionBuilder(IFieldMapper fieldMapper)
            : base(fieldMapper)
        {
        }

        public override WhereExpression BuildExpressionForOperator(IOperatorOrValue operatorOrValue, WhereExpression whereExpression, FieldQuery fieldQuery)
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
            else if (operatorOrValue is LikeOperator likeOperator)
            {
                return BuildExpressionForLikeOperator(likeOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is EditDistanceOperator editDistanceOperator)
            {
                return BuildExpressionForEditDistanceOperator(editDistanceOperator, whereExpression, fieldQuery);
            }
            else
            {
                throw new QueryBuildingException("Operator type was not taken care of. This should not have happened.");
            }
        }

        internal override WhereExpression BuildExpressionForEqualityOperator(EqualityOperator equalityOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            if (equalityOperator.IsEqual is NullValue)
            {
                WhereExpression nullExpression = base.BuildExpressionForEqualityOperator(equalityOperator, whereExpression, fieldQuery);
                WhereExpression emptyStringExpression = base.BuildExpressionForEqualityOperator(new EqualityOperator(new StringValue("")), nullExpression, fieldQuery);
                return WhereExpression.OrElse(nullExpression, emptyStringExpression).WithParentheses();
            }
            return base.BuildExpressionForEqualityOperator(equalityOperator, whereExpression, fieldQuery);
        }

        internal override WhereExpression BuildExpressionForNotOperator(NotOperator notOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            if (notOperator.Not is NullValue)
            {
                WhereExpression nullExpression = base.BuildExpressionForNotOperator(notOperator, whereExpression, fieldQuery);
                WhereExpression emptyStringExpression = base.BuildExpressionForNotOperator(new NotOperator(new StringValue("")), nullExpression, fieldQuery);
                return WhereExpression.AndAlso(nullExpression, emptyStringExpression).WithParentheses();
            }
            return base.BuildExpressionForNotOperator(notOperator, whereExpression, fieldQuery);
        }

        WhereExpression BuildExpressionForEditDistanceOperator(EditDistanceOperator editDistanceOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            int maximumDistance = editDistanceOperator.MaximumDistance;
            (string dbField, string pattern) = FieldMapper.GetMappedFieldAndValue(fieldQuery.FieldName, editDistanceOperator.Value);

            List<DbParameter> dbParameters = new List<DbParameter>();
            string patternParameterName = string.Format(@"@{0}_{1}", fieldQuery.FieldName, whereExpression.Position);
            dbParameters.Add(new SqlParameter(patternParameterName, pattern));
            string maxDistParameterName = string.Format(@"@max_{0}", whereExpression.Position+1);
            dbParameters.Add(new SqlParameter(maxDistParameterName, maximumDistance));
            return new WhereExpression(string.Format("[dbo].[Levenshtein]({0},{1}) <= {2}", dbField, patternParameterName, maxDistParameterName), dbParameters, whereExpression.Position).WithParentheses();
        }

        WhereExpression BuildExpressionForLikeOperator(LikeOperator likeOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            IValue likeValue = new StringValue(likeOperator.Like);
            return BuildExpressionForOperator(likeValue, WhereExpressionOperatorSqlTemplate.LIKE, whereExpression, fieldQuery).WithParentheses();
        }

        internal override WhereExpression BuildExpressionForInOperator(InOperator inOperator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            return base.BuildExpressionForInOperator(inOperator, whereExpression, fieldQuery);
        }


    }
}
