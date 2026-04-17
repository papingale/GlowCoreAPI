using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.Operators;
using GlowCoreJsonQuery.Query.Operators.LogicalOperators;
using GlowCoreJsonQuery.Query.Values;
using System.Collections.Generic;
using System.Linq.Expressions;
namespace GlowCoreJsonQuery.ExpressionBuilder
{
    class DefaultOperatorExpressionBuilder
    {
        public virtual Expression BuildExpressionForOperator(IOperatorOrValue operatorOrValue, Expression fieldExpression, FieldQuery fieldQuery)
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
            else if (operatorOrValue is IValue value)
            {
                subExpression = BuildExpressionForIValue(value, fieldExpression, fieldQuery);
            }
            else
            {
                throw new QueryBuildingException("Operator or value type " + operatorOrValue.GetType() + " is unexpected for field " + fieldQuery.FieldName);
            }
            return subExpression;
        }

        internal virtual Expression BuildExpressionForEqualityOperator(EqualityOperator equalityOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForOperator(equalityOperator.IsEqual, member, fieldQuery);
            return Expression.Equal(member, right);
        }

        internal Expression BuildExpressionForIValue(IValue value, Expression member, FieldQuery fieldQuery)
        {
            return Expression.Convert(Expression.Constant(value.GetValue()), member.Type);
        }

        internal virtual Expression BuildExpressionForNotOperator(NotOperator notOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression right = BuildExpressionForOperator(notOperator.Not, member, fieldQuery);
            return Expression.NotEqual(member, right);
        }

        internal virtual Expression BuildExpressionForInOperator(InOperator inOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression tmp = Expression.Constant(false);
            foreach (IOperatorOrValue item in inOperator.In)
            {
                Expression itemExpression = BuildExpressionForOperator(item, member, fieldQuery);
                Expression isEqualExpression = Expression.Equal(member, itemExpression);
                tmp = Expression.Or(tmp, isEqualExpression);
            }

            return tmp;
        }
        internal Expression BuildExpressionForNotInOperator(NotInOperator ninOperator, Expression member, FieldQuery fieldQuery)
        {
            Expression tmp = Expression.Constant(true);
            foreach (IOperatorOrValue item in ninOperator.NotIn)
            {
                Expression itemExpression = BuildExpressionForOperator(item, member, fieldQuery);
                Expression isNotEqualExpression = Expression.NotEqual(member, itemExpression);
                tmp = Expression.And(tmp, isNotEqualExpression);
            }

            return tmp;
        }

        internal Expression BuildExpressionForAndOperator(AndOperator andOperator, Expression member, FieldQuery fieldQuery)
        {
            List<IOperatorOrValue> list = andOperator.ListOfValues;

            if (list.Count == 0)
            {
                throw new QueryBuildingException("An $and operation may never be empty.");
            }

            Expression tmp = Expression.Constant(true);

            foreach (IOperatorOrValue item in list)
            {
                tmp = Expression.AndAlso(tmp, BuildExpressionForOperator(item, member, fieldQuery));
            }

            return tmp;
        }


        internal Expression BuildExpressionForOrOperator(OrOperator orOperator, Expression member, FieldQuery fieldQuery)
        {
            List<IOperatorOrValue> list = orOperator.ListOfValues;

            if (list.Count == 0)
            {
                throw new QueryBuildingException("An $or operation may never be empty.");
            }

            Expression tmp = Expression.Constant(false);
            foreach (IOperatorOrValue item in list)
            {
                tmp = Expression.OrElse(tmp, BuildExpressionForOperator(item, member, fieldQuery));
            }

            return tmp;
        }

    }
}
