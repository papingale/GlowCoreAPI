
using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace GlowCoreAPI.Filters
{
    public class ForeignKeyExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is ForeignKeyException e)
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

