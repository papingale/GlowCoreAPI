
using System.Net;
using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GlowCoreAPI.Filters
{
     
    public class InputDtoIsNullExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is InputDtoIsNullException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                    Error = "Input DTO is null"
                });

                context.ExceptionHandled = true;
            }
        }
    }
}