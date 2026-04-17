using GlowCoreJsonQuery.ExpressionBuilder;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Query.SQLStringBuilder;
using GlowCoreJsonQuery.Sort;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace GlowCoreJsonQuery.Service
{
    public class SqlQueryService<TDto, TEntity> where TDto : class where TEntity : class
    {
        private readonly ITypedFieldMapper<TDto, TEntity> fieldMapper;
        private readonly WhereExpressionBuilder whereExpressionBuilder;
        private readonly OrderByExpressionBuilder orderByExpressionBuilder;
        private readonly FieldTyper<TDto> fieldTyper = new FieldTyper<TDto>();
        private static readonly string statementTemplateOrderFirst = "SELECT TOP {0} {1} FROM {3} WHERE {4} {5}";
        private static readonly string statementTemplateOrderLast = "SELECT {1} FROM (SELECT TOP {0} {2} FROM {3} WHERE {4}) unordered {5}";

        public SqlQueryService(ITypedFieldMapper<TDto, TEntity> fieldMapper)
        {
            this.fieldMapper = fieldMapper;
            this.whereExpressionBuilder = new WhereExpressionBuilder(fieldMapper);
            this.orderByExpressionBuilder = new OrderByExpressionBuilder(fieldMapper);
        }

        public IEnumerable<TEntity> QueryAndSort(IQueryModel queryModel, ISqlQueryExecutor<TEntity> queryExecutor, int maxTotalNumberOfElements, bool orderFirst, SortModel sort = default)
        {
            queryModel = fieldTyper.AddTypesToModel(queryModel);
            WhereExpression whereExpression = whereExpressionBuilder.BuildExpressionForQueryModel(queryModel);
            OrderByExpression orderByExpression = orderByExpressionBuilder.BuildExpressionForSortModel(sort);
            string statementTemplate = CreateStatementTemplate(orderFirst);
            string statement = string.Format(statementTemplate, maxTotalNumberOfElements, fieldMapper.GetOuterSelectExpression(), fieldMapper.GetInnerSelectExpression(), queryExecutor.GetTableName(), whereExpression.SQL, orderByExpression.SQL).Trim();
            return queryExecutor.ExecuteQuery(statement, whereExpression.Parameters);
        }

        public IEnumerable<TEntity> QueryAndSort(IQueryModel queryModel, ISqlQueryExecutor<TEntity> queryExecutor, int maxTotalNumberOfElements, int offset, int limit, SortModel sort = default)
        {
            if (offset == 0 || limit == 0)
            {
                return QueryAndSort(queryModel, queryExecutor, maxTotalNumberOfElements, true, sort);
            }
            queryModel = fieldTyper.AddTypesToModel(queryModel);
            WhereExpression whereExpression = whereExpressionBuilder.BuildExpressionForQueryModel(queryModel);
            OrderByExpression orderByExpression = orderByExpressionBuilder.BuildExpressionForSortModel(sort);
            string orderBySql = orderByExpression.Empty ? "ORDER BY " + fieldMapper.GetOuterSelectExpression() : orderByExpression.SQL;
            List<DbParameter> dbParameters = new List<DbParameter>();
            dbParameters.AddRange(whereExpression.Parameters);
            dbParameters.Add(new SqlParameter("@offset", offset));
            dbParameters.Add(new SqlParameter("@limit", limit));
            string statementTemplate = CreateStatementTemplateOffsetLimit();
            string statement = string.Format(statementTemplate, maxTotalNumberOfElements, fieldMapper.GetOuterSelectExpression(), fieldMapper.GetInnerSelectExpression(), queryExecutor.GetTableName(), whereExpression.SQL, orderBySql).Trim();
            return queryExecutor.ExecuteQuery(statement, dbParameters.ToArray());
        }

        private string CreateStatementTemplate(bool orderFirst)
        {
            if (orderFirst)
            {
                return statementTemplateOrderFirst;
            }
            return statementTemplateOrderLast;
        }

        private string CreateStatementTemplateOffsetLimit()
        {
            return "WITH Result AS (SELECT TOP {0} {1}, ROW_NUMBER() OVER ({5}) RowNum FROM {3} WHERE {4}) SELECT {1} FROM Result WHERE RowNum >= @offset AND RowNum < @offset + @limit";
        }
    }
}
