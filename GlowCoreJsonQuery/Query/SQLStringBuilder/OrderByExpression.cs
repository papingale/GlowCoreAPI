using GlowCoreJsonQuery.Sort;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    public class OrderByExpression
    {
        private static readonly string validOrderByExpressionForEmptyness = string.Empty;
        private readonly List<string> expressions = new List<string>();

        public string SQL
        {
            get
            {
                string joinedExpression = string.Join(",", expressions);
                return joinedExpression.Length == 0 ? validOrderByExpressionForEmptyness : "ORDER BY " + joinedExpression;
            }
        }

        public bool Empty
        {
            get
            {
                return SQL == validOrderByExpressionForEmptyness;
            }
        }

        public OrderByExpression()
        {
        }

        public OrderByExpression(string fieldName, Direction direction)
        {
            expressions.Add(string.Format("{0} {1}", fieldName, direction == Direction.ASCENDING ? "ASC" : "DESC"));
        }

        public static OrderByExpression AndSortBy(OrderByExpression lhs, OrderByExpression rhs)
        {
            OrderByExpression result = new OrderByExpression();
            result.expressions.AddRange(lhs.expressions);
            result.expressions.AddRange(rhs.expressions);
            return result;
        }
    }
}
