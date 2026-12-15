using Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace WebApi.ErrorHandling
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is ValidationException valex)
            {
                var errors = valex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                await Results.ValidationProblem(errors).ExecuteAsync(httpContext);
                return true;
            }

            if (exception is NotFoundException nex)
            {
                await Results.Problem(
                    title: "Neispravni podaci",
                    detail: nex.Message,
                    statusCode: StatusCodes.Status400BadRequest).ExecuteAsync(httpContext);
                return true;
            }
            if (exception is AuthException authEx)
            {
                await Results.Problem(
                    title: "Greska pri autentikaciji",
                    detail: authEx.Message,
                    statusCode: StatusCodes.Status400BadRequest).ExecuteAsync(httpContext);
                return true;
            }
            return false;
        }

    }
}
