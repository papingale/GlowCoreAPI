using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using GlowCoreAPI.Domain.Exceptions;

namespace GlowCoreAPI.Base.Filters
{

    public class ServiceInUnhealthyConditionExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is ServiceInUnhealthyConditionException e)
            {
                context.Result = new ObjectResult(new
                {
                    Message = e.Message,
                    Error = "Service is in an unhealthy condition"
                })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };

                context.ExceptionHandled = true;
            }
        }
    }
    //public class ServiceInUnhealthyConditionExceptionFilterAttribute : ExceptionFilterAttribute
    //{
    //    public override void OnException(HttpActionExecutedContext context)
    //    {
    //        if (context.Exception is ServiceInUnhealthyConditionException e)
    //        {
    //            var responseMessage = new HttpResponseMessage(HttpStatusCode.InternalServerError)
    //            {
    //                Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())
    //            };

    //            throw new HttpResponseException(responseMessage);

    //        }
    //        ;
    //    }
    //}
}


