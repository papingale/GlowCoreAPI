using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Operators.OrdinalOperators;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    class OrdinalExpressionBuilder : DefaultOperatorExpressionBuilder
    {
        public OrdinalExpressionBuilder(IFieldMapper fieldMapper)
            : base(fieldMapper)
        {
        }

        public override WhereExpression BuildExpressionForOperator(IOperatorOrValue operatorOrValue, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            if (operatorOrValue is LessThanOperator lessThanOperator)
            {
                return BuildExpressionForLessThanComparison(lessThanOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is LessThanOrEqualOperator lessThanOrEqualOperator)
            {
                return BuildExpressionForLessThanOrEqualComparison(lessThanOrEqualOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is GreaterThanOperator greaterThanOperator)
            {
                return BuildExpressionForGreaterThanComparison(greaterThanOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is GreaterThanOrEqualOperator greaterThanOrEqualOperator)
            {
                return BuildExpressionForGreaterThanOrEqualComparison(greaterThanOrEqualOperator, whereExpression, fieldQuery);
            }
            else if (operatorOrValue is AndOperator andOperator)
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

        WhereExpression BuildExpressionForLessThanComparison(LessThanOperator @operator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            return BuildExpressionForOperator(@operator.LessThan, WhereExpressionOperatorSqlTemplate.LESSTHAN, whereExpression, fieldQuery);
        }

        WhereExpression BuildExpressionForLessThanOrEqualComparison(LessThanOrEqualOperator @operator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            return BuildExpressionForOperator(@operator.LessThanOrEqual, WhereExpressionOperatorSqlTemplate.LESSTHANOREQUALS, whereExpression, fieldQuery);
        }

        WhereExpression BuildExpressionForGreaterThanComparison(GreaterThanOperator @operator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            return BuildExpressionForOperator(@operator.GreaterThan, WhereExpressionOperatorSqlTemplate.GREATERTHAN, whereExpression, fieldQuery);
        }

        WhereExpression BuildExpressionForGreaterThanOrEqualComparison(GreaterThanOrEqualOperator @operator, WhereExpression whereExpression, FieldQuery fieldQuery)
        {
            return BuildExpressionForOperator(@operator.GreaterThanOrEqual, WhereExpressionOperatorSqlTemplate.GREATERTHANOREQUALS, whereExpression, fieldQuery);
        }
    }
}
