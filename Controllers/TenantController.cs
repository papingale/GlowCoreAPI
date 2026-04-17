using GlowCoreAPI.Common;
using GlowCoreAPI.Services.Tenant;
using GlowCoreAPI.Utils;
using GlowCoreJsonQuery.Query.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace GlowCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class TenantController : QueryingDefinitionDataController<TenantDto, int>
    {
        private readonly ITenantService _service;
        private readonly AppSettings _settings;
        public TenantController(ITenantService service, IOptions<AppSettings> options)
         : base(service)
        {
            _service = service;
            _settings = options.Value;
        }
        ///<remarks>
        ///This API gets all Tenants.
        ///</remarks>
        ///<param name="q">Use q parameter to Query the output, input has to be in JSON format. (Eg: {"id":1}</param>
        ///<param name="s">Use s parameter to Query the output, input has to be in JSON format. (Eg: {"id": -1} Where -1 is descending)</param>
        ///<param name="paging">Boolean parameter to enable to get extra information and paging. Is per default enabled.</param>
        ///<param name="offset">With offset you can start outputting from a specific range, for example starting at the 100th entry. Is per default on 0.</param>
        ///<param name="limit">With limit you can only select the next 1000 Entries for example. Is per default disabled until value is entered.</param>
        ///<param name="total">With total you can limit the actual entries read from the DB. Is per default disabled until value is entered.</param>
        ///<param name="fields">Simple list of fields you want to output (Eg. "id,name"). Per Default all fields are returned.</param>
        ///<param name="distinct">Boolean Parameter which enables to only get distinct entries back. Per Default this is false.</param>
    [Route("v{version:apiVersion}/tenants")]
    [HttpGet]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ApiVersion("1")]
    [ApiVersion("2")]
    [ApiVersion("3")]
    [ApiVersion("4")]
    public IActionResult GetAll([FromQuery] string q = "{}", [FromQuery] string s = "{}", [FromQuery] bool paging = true, [FromQuery] int offset = 0, [FromQuery] int limit = 0,
        [FromQuery] int total = 0, [FromQuery] string fields = "", [FromQuery] bool distinct = false)
    {

        /*
        string defaultTenantGuid = _settings.DefaultTenantGuid;
        try
        {
            q = JsonFilterHelper.EnsureTenantInQuery(q, defaultTenantGuid, "tenantGuid");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

        IEnumerable<string> headerValues;
        string glowTenantGuidHeader = null;
        */
        /*
        if (Request.Headers.TryGetValues("glowTenantGuid", out headerValues))
        {
            glowTenantGuidHeader = headerValues.FirstOrDefault();
        }


        if (string.IsNullOrWhiteSpace(glowTenantGuid))
        {
            return BadRequest("Parameter 'glowTenantGuid' is required.");
        }
        */

        var aaa = JsonConvert.DeserializeObject<IQueryModel>(q);
        var fieldnames = JsonConvert.DeserializeObject<IQueryModel>(q).GetFieldNames();

        /*
        if (!fieldnames.Contains("tenantGuid"))
        {
            return BadRequest("Parameter 'tenantGuid' is required.");
        }
        */

        /* Filter q parameter example 
         * 
         * 
         * {"tenantId": "123"}
         * 
         * tenantId is in list:
         * {"tenantGuid": {"$in": ["44DE6101-0180-400C-9D2F-1087F0C9717E", "E2645998-DBE4-4C09-8464-1D47DCB62282"]}}
         * 
         * 
         * AND operator:
         * {"$and": [{"tenantGuid": "44DE6101-0180-400C-9D2F-1087F0C9717E"}, {"name": "Great Lakes"}]} 
         * 
        */

        QueryDefinition.Builder builder = QueryDefinition.NewBuilder();
        builder.SetQueryModel(q)
                .SetSortModel(s)
                .SetPaging(paging)
                .SetOffset(offset)
                .SetLimit(limit)
                .SetFields(fields)
                .SetDistinct(distinct);
        if (total > 0)
        {
            builder.SetTotal(total);
        }
        IQueryDefinition queryDefinition = builder.Build();
        return QueryAndSort(queryDefinition);
    }

    ///<remarks>
    ///This API creates an Tenant.
    ///</remarks>
    ///<param name="dto">JSON Payload to create the object</param>
    [Route("v{version:apiVersion}/tenants")]
    [HttpPost]
    [ApiVersion("1")]
    [ApiVersion("3")]
    public new IActionResult Create([FromBody] TenantDto dto)
    {
        if (String.IsNullOrEmpty(dto.tenantGuid))
        {
            return BadRequest("Payload requires 'tenantGuid' to be filled.");
        }
        return base.Create(dto);
    }

    ///<remarks>
    ///This API updates an Tenant.
    ///</remarks>
    ///<param name="dto">JSON Payload of the updated object.</param>
    ///<param name="id">Id of the objects which should be updated.</param>
    [Route("v{version:apiVersion}/tenants/{id}")]
    [HttpPost]
    [ApiVersion("1")]
    [ApiVersion("3")]
    public new IActionResult Update([FromQuery] int id, [FromBody] TenantDto dto)
    {

        //var a = ConfigurationManager.

        /*
        Guid emptyGuid = Guid.Parse("00000000-0000-0000-0000-000000000000");
        if (id != dto.id && emptyGuid != dto.id)
        {
            try
            {
                // Update primary key manually via service
                _service.UpdateTenantId(id, dto.id);

                return base.Update(dto.id, dto);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
        */
        return base.Update(id, dto);
    }
}
}
