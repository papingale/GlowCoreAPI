
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using GlowCoreAPI.Domain.Exceptions;
namespace GlowCoreAPI.Filters
{
    public class ForbiddenExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is ForbiddenException e)
            {
                context.Result = new ObjectResult(new
                {
                    Message = e.Message,
                    Error = "Access forbidden"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };

                context.ExceptionHandled = true;
            }
        }
    }
}
