using GlowCoreAPI.Common;
using GlowCoreAPI.Infrastructure.Pagination;
using GlowCoreAPI.Services.SubjectivityHistoryView;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace GlowCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class SubjectivityHistoryViewController : ControllerBase
    {
        private readonly ISubjectivityHistoryViewService service;
        private readonly AppSettings _settings;
        public SubjectivityHistoryViewController(ISubjectivityHistoryViewService service, IOptions<AppSettings> options)
        {
            this.service = service;
            _settings = options.Value;
        }

        ///<remarks>
        ///This API gets the History of a Subjectivity and its linked Items.
        ///</remarks>
        ///<param name="q">Use q parameter to Query the output, input has to be in JSON format. (Eg: {"id":1}</param>
        ///<param name="s">Use s parameter to Query the output, input has to be in JSON format. (Eg: {"id": -1} Where -1 is descending)</param>
        ///<param name="paging">Boolean parameter to enable to get extra information and paging. Is per default enabled.</param>
        ///<param name="offset">With offset you can start outputting from a specific range, for example starting at the 100th entry. Is per default on 0.</param>
        ///<param name="limit">With limit you can only select the next 1000 Entries for example. Is per default disabled until value is entered.</param>
        ///<param name="total">With total you can limit the actual entries read from the DB. Is per default disabled until value is entered.</param>
        ///<param name="fields">Simple list of fields you want to output (Eg. "id,name"). Per Default all fields are returned.</param>
        ///<param name="distinct">Boolean Parameter which enables to only get distinct entries back. Per Default this is false.</param>
        ///<param name="orderfirst">Boolean Parameter which Orders the entries first. By Default on false.</param>
        [Route("v{version:apiVersion}/subjectivityHistoryView")]
        [HttpGet]
        [ProducesResponseType(typeof(SubjectivityHistoryViewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ApiVersion("1")]
        [ApiVersion("3")]
        public IActionResult GetAll([FromQuery] string q = "{}", [FromQuery] string s = "{}", [FromQuery] int offset = 0, [FromQuery] int limit = 0, [FromQuery] int total = 0, [FromQuery] bool paging = true, [FromQuery] bool orderfirst = false, [FromQuery] string fields = "", [FromQuery] bool distinct = false)
        {
            IQueryModel queryModel = JsonConvert.DeserializeObject<IQueryModel>(q);
            SortModel sortModel = JsonConvert.DeserializeObject<SortModel>(s);
            List<SubjectivityHistoryViewDto> subjectivityHistories;
            if (total > 0)
            {
                subjectivityHistories = service.QueryAndSort(queryModel, sortModel, total, orderfirst);
            }
            else
            {
                subjectivityHistories = service.QueryAndSort(queryModel, sortModel, Int32.MaxValue, orderfirst);
            }
            List<IDictionary<string, object>> subjectivityHistoriesSelectedFields = FieldSelector<SubjectivityHistoryViewDto>.Select(subjectivityHistories, fields, distinct).ToList();
            if (!paging)
            {
                return Ok(subjectivityHistories);
            }
            PagedList<IDictionary<string, object>> pagedList = Pager<IDictionary<string, object>>.ListToPagedList(subjectivityHistoriesSelectedFields, offset, limit);
            return Ok(pagedList);
        }
    }
}


