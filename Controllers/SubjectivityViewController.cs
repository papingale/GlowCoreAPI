using GlowCoreAPI.Common;
using GlowCoreAPI.Services.SubjectivityHistory;
using GlowCoreAPI.Services.SubjectivityView;
using GlowCoreAPI.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GlowCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class SubjectivityViewController : QueryingDefinitionDataController<SubjectivityViewDto, int>
    {
        private readonly ISubjectivityViewService _service;
        private readonly AppSettings _settings;
        public SubjectivityViewController(ISubjectivityViewService service, IOptions<AppSettings> options)
        : base(service)
        {
            _service = service;
            _settings = options.Value;
        }

        ///<remarks>
        ///This API gets all Subjectivities and their linked Informations.
        ///</remarks>
        ///<param name="q">Use q parameter to Query the output, input has to be in JSON format. (Eg: {"id":1}</param>
        ///<param name="s">Use s parameter to Query the output, input has to be in JSON format. (Eg: {"id": -1} Where -1 is descending)</param>
        ///<param name="paging">Boolean parameter to enable to get extra information and paging. Is per default enabled.</param>
        ///<param name="offset">With offset you can start outputting from a specific range, for example starting at the 100th entry. Is per default on 0.</param>
        ///<param name="limit">With limit you can only select the next 1000 Entries for example. Is per default disabled until value is entered.</param>
        ///<param name="total">With total you can limit the actual entries read from the DB. Is per default disabled until value is entered.</param>
        ///<param name="fields">Simple list of fields you want to output (Eg. "id,name"). Per Default all fields are returned.</param>
        ///<param name="distinct">Boolean Parameter which enables to only get distinct entries back. Per Default this is false.</param>
        [Route("v{version:apiVersion}/subjectivityView")]
        [HttpGet]
        [ProducesResponseType(typeof(SubjectivityViewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ApiVersion("1")]
        [ApiVersion("2")]
        [ApiVersion("3")]
        public IActionResult GetAll([FromQuery] string q = "{}", [FromQuery] string s = "{}", [FromQuery] bool paging = true, [FromQuery] int offset = 0, [FromQuery] int limit = 0,
            [FromQuery] int total = 0, [FromQuery] string fields = "", [FromQuery] bool distinct = false)
        {
            string defaultTenantGuid = _settings.DefaultTenantGuid;
            try
            {
                q = JsonFilterHelper.EnsureTenantInQuery(q, defaultTenantGuid, "tenantGuid");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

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
    }
}


