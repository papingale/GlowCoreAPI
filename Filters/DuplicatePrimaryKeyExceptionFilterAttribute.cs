using GlowCoreAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GlowCoreAPI.Filters
{
    public class DuplicatePrimaryKeyExceptionFilterAttribute : ExceptionFilterAttribute
    {

        //public override void OnException(ExceptionContext context)
        //{
        //    if (context.Exception is DuplicatePrimaryKeyException e)
        //    {
        //        var responseMessage = new HttpResponseMessage(HttpStatusCode.BadRequest)
        //        {
        //            Content = new ObjectContent(e.GetType(), e, new JsonMediaTypeFormatter())

        //        };

        //        throw new HttpResponseException(responseMessage);

        //    }
        //}

        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is DuplicatePrimaryKeyException e)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    Message = e.Message,
                    //Key = e.PrimaryKeyValue,   // optional if you have such a property
                    Error = "Duplicate primary key"
                });

                context.ExceptionHandled = true;
            }
        }
    }
}
