using GlowCoreAPI.Common;
using GlowCoreAPI.Services.Subjectivity;
using GlowCoreAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GlowCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class SubjectivityController : QueryingDefinitionDataController<SubjectivityDto, int>
    {
        private readonly ISubjectivityService _service;
        private readonly AppSettings _settings;

        public SubjectivityController(ISubjectivityService service, IOptions<AppSettings> options)
        : base(service)
        {
            _service = service;
            _settings = options.Value;
        }
        ///<remarks>
        ///This API gets all Subjectivities.
        ///</remarks>
        ///<param name="q">Use q parameter to Query the output, input has to be in JSON format. (Eg: {"id":1}</param>
        ///<param name="s">Use s parameter to Query the output, input has to be in JSON format. (Eg: {"id": -1} Where -1 is descending)</param>
        ///<param name="paging">Boolean parameter to enable to get extra information and paging. Is per default enabled.</param>
        ///<param name="offset">With offset you can start outputting from a specific range, for example starting at the 100th entry. Is per default on 0.</param>
        ///<param name="limit">With limit you can only select the next 1000 Entries for example. Is per default disabled until value is entered.</param>
        ///<param name="total">With total you can limit the actual entries read from the DB. Is per default disabled until value is entered.</param>
        ///<param name="fields">Simple list of fields you want to output (Eg. "id,name"). Per Default all fields are returned.</param>
        ///<param name="distinct">Boolean Parameter which enables to only get distinct entries back. Per Default this is false.</param>
        [Route("v{version:apiVersion}/subjectivities")]
        [HttpGet]
        [ProducesResponseType(typeof(SubjectivityDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]        
        [ApiVersion("1")]
        [ApiVersion("3")]
        public IActionResult GetAll([FromQuery] string q = "{}", [FromQuery] string s = "{}", [FromQuery] bool paging = true, [FromQuery] int offset = 0, [FromQuery] int limit = 0,
            [FromQuery] int total = 0, [FromQuery] string fields = "", [FromQuery] bool distinct = false)
        {

            /*// to fetch the details from APIM
             var ctx = HttpContext.Items["RequestContext"] as RequestContext; 

             // Extract headers safely
             string? bearerToken = ctx.BearerToken.FirstOrDefault().ToString();
             string? tenantId = ctx.TenantId.FirstOrDefault().ToString();
             string? subscriptionKey = ctx.SubscriptionKey.FirstOrDefault().ToString();

             // Optional: sanitize token (remove "Bearer ")
             string? token = bearerToken?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true
             ? bearerToken.Substring("Bearer ".Length).Trim()
             : bearerToken;

             // Validate required headers
             if (string.IsNullOrWhiteSpace(token))
                 return BadRequest("Missing Authorization Bearer token.");

             if (string.IsNullOrWhiteSpace(tenantId))
                 return BadRequest("Missing X-Tenant-ID header.");

             if (string.IsNullOrWhiteSpace(subscriptionKey))
                 return BadRequest("Missing Ocp-Apim-Subscription-Key.");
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
            return  QueryAndSort(queryDefinition);
        }

        ///<remarks>
        ///This API creates a subjectivity.
        ///</remarks>
        ///<param name="dto">JSON Payload to create the object</param>
        [Route("v{version:apiVersion}/subjectivities")]
        [HttpPost]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public new IActionResult Create([FromBody] SubjectivityDto dto)
        {
            return base.Create(dto);
        }

        ///<remarks>
        ///This API creates subjectivties in bulk.
        ///</remarks>
        ///<param name="dtos">List of JSON Payloads (Eg. [{...},{...}]) which should be created.</param>
        [Route("v{version:apiVersion}/subjectivities/bulkCreate")]
        [HttpPost]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public new IActionResult BulkCreate([FromBody] IEnumerable<SubjectivityDto> dtos)
        {
            return base.BulkCreate(dtos);
        }

        ///<remarks>
        ///This API updates a subjectivity.
        ///</remarks>
        ///<param name="dto">JSON Payload of the updated object.</param>
        ///<param name="id">Id of the objects which should be updated.</param>
        [Route("v{version:apiVersion}/subjectivities/{id}")]
        [HttpPost]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public new IActionResult Update([FromQuery] int id, [FromBody] SubjectivityDto dto)
        {
            return base.Update(id, dto);
        }

        ///<remarks>
        ///This API updates subjectivities in bulk.
        ///</remarks>
        ///<param name="dtos">List of JSON Payloads (Eg. [{...},{...}]) which should be updates. In these the Ids have to be present!</param>
        [Route("v{version:apiVersion}/subjectivities/bulkUpdate")]
        [HttpPost]
        [ApiVersion("1")]
        [ApiVersion("2")]
        [ApiVersion("3")]
        public new IActionResult BulkCreateAndUpdate([FromBody] IEnumerable<SubjectivityDto> dtos)
        {
            return base.BulkCreateAndUpdate(dtos);
        }

        ///<remarks>
        ///This API deletes subjectivities.
        ///</remarks>
        ///<param name="ids">List of Ids given in a normal list (Eg. 1,2,3) of objects to be deleted.</param>
        [Route("v{version:apiVersion}/subjectivities")]
        [HttpDelete]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public new IActionResult BulkDelete([FromQuery] List<int> ids)
        {
            return base.BulkDelete(ids);
        }
    }
}
