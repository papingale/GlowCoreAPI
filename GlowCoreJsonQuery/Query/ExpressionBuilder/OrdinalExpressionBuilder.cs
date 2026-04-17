using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Operators.OrdinalOperators;
using GlowCoreJsonQuery.Query.Values;
using System.Linq.Expressions;

namespace GlowCoreJsonQuery.ExpressionBuilder
{
    class OrdinalExpressionBuilder : DefaultOperatorExpressionBuilder
    {

        public override Expression BuildExpressionForOperator(IOperatorOrValue operatorOrValue, Expression fieldExpression, FieldQuery fieldQuery)
        {
            Expression subExpression;

            if (operatorOrValue is LessThanOperator lessThanOperator)
            {
                subExpression = BuildExpressionForLessThanComparison(lessThanOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is LessThanOrEqualOperator lessThanOrEqualOperator)
            {
                subExpression = BuildExpressionForLessThanOrEqualComparison(lessThanOrEqualOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is GreaterThanOperator greaterThanOperator)
            {
                subExpression = BuildExpressionForGreaterThanComparison(greaterThanOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is GreaterThanOrEqualOperator greaterThanOrEqualOperator)
            {
                subExpression = BuildExpressionForGreaterThanOrEqualComparison(greaterThanOrEqualOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is AndOperator andOperator)
            {
                subExpression = BuildExpressionForAndOperator(andOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is OrOperator orOperator)
            {
                subExpression = BuildExpressionForOrOperator(orOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is EqualityOperator equalityOperator)
            {
                subExpression = BuildExpressionForEqualityOperator(equalityOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is NotOperator notOperator)
            {
                subExpression = BuildExpressionForNotOperator(notOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is InOperator inOperator)
            {
                subExpression = BuildExpressionForInOperator(inOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is NotInOperator ninOperator)
            {
                subExpression = BuildExpressionForNotInOperator(ninOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is IValue value)
            {
                subExpression = BuildExpressionForIValue(value, fieldExpression, fieldQuery);
            }
            else
            {
                throw new QueryBuildingException("Operator or value type " + operatorOrValue.GetType() + " is unexpected for ordinal value field " + fieldQuery.FieldName);
            }
            return subExpression;
        }

        Expression BuildExpressionForLessThanComparison(LessThanOperator @operator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForIValue(@operator.LessThan, member, fieldQuery);
            return Expression.LessThan(member, right);
        }

        Expression BuildExpressionForLessThanOrEqualComparison(LessThanOrEqualOperator @operator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForIValue(@operator.LessThanOrEqual, member, fieldQuery);
            return Expression.LessThanOrEqual(member, right);
        }

        Expression BuildExpressionForGreaterThanComparison(GreaterThanOperator @operator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForIValue(@operator.GreaterThan, member, fieldQuery);
            return Expression.GreaterThan(member, right);
        }

        Expression BuildExpressionForGreaterThanOrEqualComparison(GreaterThanOrEqualOperator @operator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForIValue(@operator.GreaterThanOrEqual, member, fieldQuery);
            return Expression.GreaterThanOrEqual(member, right);
        }


    }
}
