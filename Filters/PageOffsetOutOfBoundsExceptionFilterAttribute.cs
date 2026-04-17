using System.Net;
using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace GlowCoreAPI.Filters
{
    //public class PageOffsetOutOfBoundsExceptionFilterAttribute : ExceptionFilterAttribute
    //{
    //    public override void OnException(HttpActionExecutedContext context)
    //    {
    //        if (context.Exception is PageOffsetOutOfBoundsException e)
    //        {
    //            var responseMessage = new HttpResponseMessage(HttpStatusCode.BadRequest)
    //            {
    //                Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())

    //            };

    //            throw new HttpResponseException(responseMessage);

    //        }
    //    }
    //}

    public class PageOffsetOutOfBoundsExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is PageOffsetOutOfBoundsException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                    Error = "Page offset out of bounds"
                });

                context.ExceptionHandled = true;
            }
        }
    }
}

