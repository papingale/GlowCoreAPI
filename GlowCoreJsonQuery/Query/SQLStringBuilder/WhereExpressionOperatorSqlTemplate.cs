namespace GlowCoreJsonQuery.Query.SQLStringBuilder
{
    class WhereExpressionOperatorSqlTemplate
    {
        public static readonly string EQUALS = @"{0}={1}";
        public static readonly string NOTEQUALS = @"{0}<>{1}";
        public static readonly string ISNULL = @"{0} IS NULL";
        public static readonly string ISNOTNULL = @"{0} IS NOT NULL";
        public static readonly string LESSTHAN = @"{0}<{1}";
        public static readonly string LESSTHANOREQUALS = @"{0}<={1}";
        public static readonly string GREATERTHAN = @"{0}>{1}";
        public static readonly string GREATERTHANOREQUALS = @"{0}>={1}";
        public static readonly string LIKE = @"{0} LIKE {1}";

        public static bool HasParameter(string theOperator)
        {
            if (theOperator == WhereExpressionOperatorSqlTemplate.ISNULL || theOperator == WhereExpressionOperatorSqlTemplate.ISNOTNULL)
            {
                return false;
            }
            return true;
        }
    }
}
