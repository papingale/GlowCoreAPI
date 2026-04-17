using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GlowCoreAPI.Filters
{
    public class FieldNameInvalidExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is FieldNameInvalidException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                   // Field = e.FieldName,   // if your exception has a FieldName property
                    Error = "Invalid field name"
                });

                context.ExceptionHandled = true;
            }
        }
    }
    //public class FieldNameInvalidExceptionFilterAttribute : ExceptionFilterAttribute
    //{
    //    public override void OnException(HttpActionExecutedContext context)
    //    {
    //        if (context.Exception is FieldNameInvalidException e)
    //        {
    //            var responseMessage = new HttpResponseMessage(HttpStatusCode.BadRequest)
    //            {
    //                Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())

    //            };

    //            throw new HttpResponseException(responseMessage);

    //        }
    //    }
    //}
}

