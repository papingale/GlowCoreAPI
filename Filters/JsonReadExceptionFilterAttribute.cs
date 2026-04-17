using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Exceptions;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace GlowCoreAPI.Filters
{
    
    //public class JsonReadExceptionFilterAttribute : ExceptionFilterAttribute
    //{
    //    public override void OnException(HttpActionExecutedContext context)
    //    {
    //        if (context.Exception is JsonReadException e)
    //        {
    //            var responseMessage = new HttpResponseMessage(HttpStatusCode.BadRequest)
    //            {
    //                Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())

    //            };

    //            throw new HttpResponseException(responseMessage);
    //        }
    //    }

    //}


    public class JsonReadExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is JsonReadException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                    Error = "JSON parsing failed"
                });

                context.ExceptionHandled = true;
            }
        }
    }
}
