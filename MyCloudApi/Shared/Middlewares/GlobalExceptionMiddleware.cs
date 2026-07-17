
using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyCloudApi.Shared.MiddleWares
{
    public class GlobalException : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statuscode, title) = exception switch
            {
                NotFoundException => ((int)HttpStatusCode.NotFound, "Data Not Found"),
                BadRequestException => ((int)HttpStatusCode.BadRequest, "Invalid Argument"),
                UnauthorizedException => ((int)HttpStatusCode.Unauthorized, "Security Rule Violation"),
                CustomException csx => (csx.StatusCode, "Business Rule Violation"),
                _ => ((int)HttpStatusCode.InternalServerError, "Internal Server Error")
            };

            var problemDetails = new ProblemDetails
            {
                Status = statuscode,
                Title = title,
                Detail = exception.Message,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            httpContext.Response.StatusCode = statuscode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}