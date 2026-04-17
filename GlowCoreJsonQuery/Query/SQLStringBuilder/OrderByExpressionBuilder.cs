using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    public class OrderByExpressionBuilder
    {
        private readonly IFieldMapper fieldMapper;

        public OrderByExpressionBuilder(IFieldMapper fieldMapper)
        {
            this.fieldMapper = fieldMapper;
        }

        public OrderByExpression BuildExpressionForSortModel(SortModel sortModel)
        {
            OrderByExpression orderBy = new OrderByExpression();
            if (sortModel == null || sortModel.SortColumns.Count == 0)
            {
                return orderBy;
            }

            foreach (SortColumn sortColumn in sortModel.SortColumns)
            {
                (string mappedFieldname, string _) = fieldMapper.GetMappedFieldAndValue(sortColumn.FieldName, "");
                orderBy = OrderByExpression.AndSortBy(orderBy, new OrderByExpression(mappedFieldname, sortColumn.Direction));
            }

            return orderBy;
        }
    }
}
