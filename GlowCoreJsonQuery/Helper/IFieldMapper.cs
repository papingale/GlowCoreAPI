using System;
using System.Collections.Generic;
using System.Text;

namespace GlowCoreJsonQuery.Helper
{
    public interface IFieldMapper
    {
        [Obsolete("Use GetInnerSelectExpression instead")]
        string GetSelectExpression();
        string GetOuterSelectExpression();
        string GetInnerSelectExpression();
        (string, string) GetMappedFieldAndValue(string field, string value);
        (string, long?) GetMappedFieldAndValue(string field, long? value);
        (string, byte?) GetMappedFieldAndValue(string field, bool value);
        (string, byte?) GetMappedFieldAndValue(string field, bool? value);
        (string, DateTime?) GetMappedFieldAndValue(string field, DateTime? value);
        (string, float?) GetMappedFieldAndValue(string field, float? value);
    }
}
