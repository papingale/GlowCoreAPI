using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.ExpressionBuilder;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GlowCoreJsonQuery.Service
{
    public class QueryService<T> where T : class
    {

        private readonly WhereExpressionBuilder<T> whereClauseBuilder;
        private readonly FieldTyper<T> fieldTyper;
        private readonly ParameterExpression parameter;

        public QueryService()
        {
            this.parameter = Expression.Parameter(typeof(T), "rootobject");
            this.whereClauseBuilder = new WhereExpressionBuilder<T>(parameter);
            this.fieldTyper = new FieldTyper<T>();
        }

        public IQueryable<T> QueryAndSort(IQueryable<T> repository,
            IQueryModel queryModel,
            SortModel sort = default)
        {
            try
            {
                queryModel = fieldTyper.AddTypesToModel(queryModel);
                Expression whereClause = whereClauseBuilder.BuildExpressionForQueryModel(queryModel);
                IQueryable<T> queried = QueryDatabaseInMemory(repository, whereClause);
                IQueryable<T> staged = StageByExpression(queried);
                IQueryable<T> ordered = OrderByColumns(staged, sort);

                return ordered;
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Query and Sort failed", e);
            }
        }

        protected virtual IQueryable<T> StageByExpression(IQueryable<T> repository)
        {
            return repository;
        }

        private IQueryable<T> QueryDatabaseInMemory(IQueryable<T> repository, Expression whereClause)
        {
            try
            {
                IQueryable<T> databaseInMemory = repository.ToList().AsQueryable();
                return databaseInMemory.Where(
                    Expression.Lambda<Func<T, bool>>(whereClause, new ParameterExpression[] { parameter }));
            }
            catch (Exception e)
            {
                throw new QueryBuildingException("Query database in memory failed: " + (whereClause == null ? "No Where-Clause could be built" : whereClause.ToString()), e);
            }
        }

        private IQueryable<T> OrderByColumns(IQueryable<T> collection, SortModel sortModel)
        {
            if (sortModel == null || sortModel.SortColumns.Count == 0)
            {
                return collection;
            }

            List<SortColumn> sortColumns = sortModel.SortColumns;
            bool isFirstColumnToOrderBy = true;
            Type itemType = typeof(T);

            ParameterExpression parameter = Expression.Parameter(itemType, "x");

            foreach (SortColumn sortColumn in sortColumns)
            {
                MemberExpression memberExpression = Expression.Property(parameter, sortColumn.FieldName);
                LambdaExpression exp = Expression.Lambda(memberExpression, parameter);

                string method = String.Empty;

                if (isFirstColumnToOrderBy)
                {
                    method = sortColumn.Direction > 0
                        ? "OrderBy"
                        : "OrderByDescending";

                    isFirstColumnToOrderBy = false;
                }

                else
                {
                    method = sortColumn.Direction > 0
                        ? "ThenBy"
                        : "ThenByDescending";
                }

                Type[] types = new Type[] { itemType, exp.Body.Type };

                var methodCallExpression = Expression.Call(typeof(Queryable), method, types,
                    collection.Expression, exp);

                collection = collection.Provider.CreateQuery<T>(methodCallExpression);
            }
            return collection;
        }
    }
}
