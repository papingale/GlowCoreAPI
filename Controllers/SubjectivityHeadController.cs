using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Common;
using GlowCoreAPI.Services.SubjectivityHead;
using GlowCoreAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GlowCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class SubjectivityHeadController: QueryingDefinitionDataController<SubjectivityHeadDto, int>
    {
        private readonly AppSettings _settings;

        public SubjectivityHeadController(
            IQueryingDefinitionDataService<SubjectivityHeadDto, int> service,
            IOptions<AppSettings> options)
            : base(service)
        {
            _settings = options.Value;
        }

        [Route("v{version:apiVersion}/subjectivityHeads")]
        [HttpGet]
        [ProducesResponseType(typeof(SubjectivityHeadDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public IActionResult GetAll(
            [FromQuery] string q = "{}",
            [FromQuery] string s = "{}",
            [FromQuery] bool paging = true,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 0,
            [FromQuery] int total = 0,
            [FromQuery] string fields = "",
            [FromQuery] bool distinct = false)
        {
            var builder = QueryDefinition.NewBuilder()
                .SetQueryModel(q)
                .SetSortModel(s)
                .SetPaging(paging)
                .SetOffset(offset)
                .SetLimit(limit)
                .SetFields(fields)
                .SetDistinct(distinct);

            if (total > 0)
                builder.SetTotal(total);

            return QueryAndSort(builder.Build());
        }

        [Route("v{version:apiVersion}/subjectivityHeads")]
        [HttpPost]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public new IActionResult Create([FromBody] SubjectivityHeadDto dto)
        {
            return base.Create(dto);
        }

        [Route("v{version:apiVersion}/subjectivityHeads/{id}")]
        [HttpPost]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public new IActionResult Update(
            [FromRoute] int id,
            [FromBody] SubjectivityHeadDto dto)
        {
            return base.Update(id, dto);
        }
    }
}
