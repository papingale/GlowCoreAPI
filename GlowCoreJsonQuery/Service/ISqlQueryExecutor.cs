using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace GlowCoreJsonQuery.Service
{
    public interface ISqlQueryExecutor<TEntity> where TEntity : class
    {
        IEnumerable<TEntity> ExecuteQuery(string sqlStatement, DbParameter[] sqlStatementParameters);
        string GetTableName();
    }
}
