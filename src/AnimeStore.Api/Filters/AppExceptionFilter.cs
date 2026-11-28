using AnimeStore.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AnimeStore.Api.Filters;

internal sealed class AppExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AppException error)
        {
            return;
        }

        context.Result = error switch
        {
            { Errors: { } errors } => new BadRequestObjectResult(new ValidationProblemDetails(errors)),
            { ErrorMessage: { } message } => new ObjectResult(new { message }) { StatusCode = error.StatusCode },
            _ => new StatusCodeResult(error.StatusCode),
        };
    }
}
