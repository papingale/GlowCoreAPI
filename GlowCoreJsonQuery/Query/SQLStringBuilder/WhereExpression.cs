using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    public class WhereExpression
    {
        private static readonly string validWhereExpressionForEmptyness = "1=1";
        private readonly List<DbParameter> dbParameters = new List<DbParameter>();

        public string SQL { get; private set; }
        public DbParameter[] Parameters 
        { 
            get
            {
                return dbParameters.ToArray();
            }
        }

        public int Position { get; } = 0;

        public bool Empty
        {
            get
            {
                return SQL == validWhereExpressionForEmptyness;
            }
        }

        public WhereExpression()
            : this(validWhereExpressionForEmptyness, 0)
        {
        }

        public WhereExpression(int pos)
            : this(validWhereExpressionForEmptyness, pos)
        {
        }

        public WhereExpression(string sql, int pos)
            : this(sql, new List<DbParameter>(), pos)
        {
        }

        public WhereExpression(string sql, List<DbParameter> dbParameters, int pos)
        {
            this.SQL = sql;
            this.dbParameters.AddRange(dbParameters);
            this.Position = pos + dbParameters.Count;
        }

        public WhereExpression WithParentheses()
        {
            return new WhereExpression(string.Format("({0})", SQL), dbParameters, Position);
        }

        public static WhereExpression AndAlso(WhereExpression lhs, WhereExpression rhs)
        {
            StringBuilder joinedSqlBuilder = new StringBuilder();
            if (!lhs.Empty)
            {
                joinedSqlBuilder.Append(lhs.SQL).Append(" AND ");
            }
            joinedSqlBuilder.Append(rhs.SQL);

            int pos = lhs.Position - lhs.Parameters.Length;
            List<DbParameter> dbParameters = new List<DbParameter>(lhs.Parameters);
            dbParameters.AddRange(rhs.Parameters);
            return new WhereExpression(joinedSqlBuilder.ToString(), dbParameters, pos);
        }

        public static WhereExpression And(WhereExpression lhs, WhereExpression rhs)
        {
            return AndAlso(lhs, rhs);
        }

        internal static WhereExpression OrElse(WhereExpression lhs, WhereExpression rhs)
        {
            StringBuilder joinedSqlBuilder = new StringBuilder();
            if (!lhs.Empty)
            {
                joinedSqlBuilder.Append(lhs.SQL).Append(" OR ");
            }
            joinedSqlBuilder.Append(rhs.SQL);

            int pos = lhs.Position - lhs.Parameters.Length;
            List<DbParameter> dbParameters = new List<DbParameter>(lhs.Parameters);
            dbParameters.AddRange(rhs.Parameters);
            return new WhereExpression(joinedSqlBuilder.ToString(), dbParameters, pos);
        }

        internal static WhereExpression Or(WhereExpression lhs, WhereExpression rhs)
        {
            return OrElse(lhs, rhs);
        }
    }
}