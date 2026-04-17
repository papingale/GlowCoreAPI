using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using GlowCoreJsonQuery.Query.Model;

public static class JsonFilterHelper
{

    public static string EnsureTenantInQuery(string q, string defaultTenantGuid, string fieldName)
    {
        var qData = JsonConvert.DeserializeObject<IQueryModel>(q);
        var fieldnames = qData.GetFieldNames();

        if (!fieldnames.Contains(fieldName))
        {
            if (!string.IsNullOrEmpty(defaultTenantGuid))
            {
                return EnrichFilterWithTenantList(q, defaultTenantGuid, fieldName);
            }
            else
            {
                throw new ArgumentException("Parameter 'tenantGuid' is required.");
            }
        }
        return q;
    }

    public static string EnrichFilterWithTenantList(string q, string tenantHeader, string fieldName)
    {
        // Handle null or empty tenantHeader
        if (string.IsNullOrWhiteSpace(tenantHeader))
            return q;

        // Parse tenantHeader into list
        var tenantGuids = tenantHeader
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .ToList();

        if (!tenantGuids.Any())
            return q;

        // Create tenant filter
        var tenantFilter = new JObject
        {
            [fieldName] = new JObject
            {
                ["$in"] = new JArray(tenantGuids)
            }
        };

        // Parse original q
        var original = JsonConvert.DeserializeObject<JObject>(q);

        // If original is empty or only contains "{}"
        if (original == null || !original.Properties().Any() || original.ToString() == "{}")
        {
            return tenantFilter.ToString(Formatting.None);
        }

        // Otherwise combine with $and
        var combined = new JObject
        {
            ["$and"] = new JArray
        {
            tenantFilter,
            original
        }
        };

        return combined.ToString(Formatting.None);
    }


    
}
