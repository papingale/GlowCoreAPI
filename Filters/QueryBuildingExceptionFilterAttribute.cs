
using System.Net;
using GlowCoreJsonQuery.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace GlowCoreAPI.Filters
{


    public class QueryBuildingExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is QueryBuildingException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                    Error = "Error occurred while building query"
                });

                context.ExceptionHandled = true;
            }
        }
    }

    //public class QueryBuildingExceptionFilterAttribute : ExceptionFilterAttribute
    //{
    //    public override void OnException(HttpActionExecutedContext context)
    //    {
    //        if (context.Exception is QueryBuildingException f)
    //        {
    //            var responseMessage = new HttpResponseMessage(HttpStatusCode.BadRequest)
    //            {
    //                Content = new ObjectContent(f.GetType(), f, new JsonMediaTypeFormatter())

    //            };

    //            throw new HttpResponseException(responseMessage);
    //        }
    //    }

    //}
}

