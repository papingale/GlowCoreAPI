using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Operators.StringOperators;
using GlowCoreJsonQuery.Query.Values;
using System;
using System.Linq.Expressions;
using System.Reflection;
using GlowCoreJsonQuery.Helper;
namespace GlowCoreJsonQuery.ExpressionBuilder
{
    class StringExpressionBuilder : DefaultOperatorExpressionBuilder
    {

        public override Expression BuildExpressionForOperator(IOperatorOrValue operatorOrValue, Expression fieldExpression, FieldQuery fieldQuery)
        {
            Expression subExpression;

            if (operatorOrValue is AndOperator andOperator)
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
            else if (operatorOrValue is LikeOperator likeOperator)
            {
                subExpression = BuildExpressionForLikeOperator(likeOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is EditDistanceOperator editDistanceOperator)
            {
                subExpression = BuildExpressionForEditDistanceOperator(editDistanceOperator, fieldExpression, fieldQuery);
            }
            else if (operatorOrValue is IValue value)
            {
                subExpression = BuildExpressionForIValue(value, fieldExpression, fieldQuery);
            }
            else
            {
                throw new QueryBuildingException("Operator or value type " + operatorOrValue.GetType() + " is unexpected for string value field " + fieldQuery.FieldName);
            }
            return subExpression;
        }

        internal override Expression BuildExpressionForEqualityOperator(EqualityOperator equalityOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForOperator(equalityOperator.IsEqual, member, fieldQuery);
            
            if (equalityOperator.IsEqual is NullValue)
            {
                return Expression.OrElse(Expression.Equal(member, right), BuildExpressionForEqualityOperator(new EqualityOperator(new StringValue("")), member, fieldQuery));
            }
            else
            {               
                MethodInfo methodInfo = typeof(String).GetMethod("Equals", new[] { typeof(string), typeof(StringComparison) });
                StringComparison comparison = GetCorrectStringComparisonValue(fieldQuery.caseSensitive);
                Expression[] _params = new Expression[] { member, Expression.Constant(comparison) };
                return Expression.Call(right, methodInfo, _params);
            }
            
        }

        private StringComparison GetCorrectStringComparisonValue(bool caseSensitive)
        {
            if (caseSensitive)
            {
                return StringComparison.InvariantCulture;
            }
            else
            {
                return StringComparison.InvariantCultureIgnoreCase;
            }
        }

        internal override Expression BuildExpressionForNotOperator(NotOperator notOperator, Expression member, FieldQuery fieldQuery)
        {
            if (notOperator.Not is NullValue)
            {
                return Expression.AndAlso(base.BuildExpressionForNotOperator(notOperator, member, fieldQuery), base.BuildExpressionForNotOperator(new NotOperator(new StringValue("")), member, fieldQuery));
            }
            return base.BuildExpressionForNotOperator(notOperator, member, fieldQuery);
        }

        Expression BuildExpressionForEditDistanceOperator(EditDistanceOperator editDistanceOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression pattern = Expression.Constant(editDistanceOperator.Value);
            Expression maximumDistance = Expression.Constant(editDistanceOperator.MaximumDistance);

            MethodInfo editMethod = typeof(StringHelper).GetMethod("LevenshteinDistanceSmallerEqual", new[] { typeof(string), typeof(string), typeof(int), typeof(bool) });

            return Expression.Call(editMethod, member, pattern, maximumDistance, Expression.Constant(fieldQuery.caseSensitive));
        }

        Expression BuildExpressionForLikeOperator(LikeOperator likeOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression pattern = Expression.Constant(likeOperator.Like);
            MethodInfo likeMethod = typeof(StringHelper).GetMethod("Like", new[] { typeof(string), typeof(string), typeof(bool) });
            return Expression.Call(likeMethod, member, pattern, Expression.Constant(fieldQuery.caseSensitive));
        }

        internal override Expression BuildExpressionForInOperator(InOperator inOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression tmp = Expression.Constant(false);
            foreach (IOperatorOrValue item in inOperator.In)
            {
                Expression itemExpression = BuildExpressionForOperator(item, member, fieldQuery);
                StringComparison comparison = GetCorrectStringComparisonValue(fieldQuery.caseSensitive);


                MethodInfo methodInfo = typeof(String).GetMethod("Equals", new[] { typeof(string), typeof(StringComparison) });
                Expression[] _params = new Expression[] { member, Expression.Constant(comparison) };
                Expression isEqualExpression = Expression.Call(itemExpression, methodInfo, _params);

                tmp = Expression.Or(tmp, isEqualExpression);
            }

            return tmp;
        }


    }
}
