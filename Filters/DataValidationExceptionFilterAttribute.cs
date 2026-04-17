
using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace GlowCoreAPI.Filters
{
    public class DataValidationExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /*
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is DataValidationException e)
            {
                var problem = new ValidationProblemDetails(e.Errors)
                {
                    Title = "Data validation failed",
                    Detail = e.Message,
                    Status = StatusCodes.Status400BadRequest
                };

                context.Result = new BadRequestObjectResult(problem);
                context.ExceptionHandled = true;
            }
        }*/
        /*
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is DataValidationException e)
            {
                var responseMessage = new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())

                };

                throw new HttpResponseException(responseMessage);

            }

        }*/

        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is DataValidationException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                    Errors = e.InnerException  // if your exception has an Errors property
                });

                context.ExceptionHandled = true;
            }
        }

    }
}
