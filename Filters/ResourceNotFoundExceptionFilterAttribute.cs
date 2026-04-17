
using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace GlowCoreAPI.Base.Filters
{
    public class ResourceNotFoundExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is ResourceNotFoundException e)
            {
                context.Result = new NotFoundObjectResult(new
                {
                    Message = e.Message,
                    Error = "Resource not found"
                });

                context.ExceptionHandled = true;
            }
        }
    }


    //public class ResourceNotFoundExceptionFilterAttribute : ExceptionFilterAttribute
    //{
    //    public override void OnException(HttpActionExecutedContext context)
    //    {
    //        if (context.Exception is ResourceNotFoundException e)
    //        {
    //            var responseMessage = new HttpResponseMessage(HttpStatusCode.NotFound)
    //            {
    //                Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())

    //            };

    //            throw new HttpResponseException(responseMessage);

    //        }
    //        ;
    //    }
    //}
}

