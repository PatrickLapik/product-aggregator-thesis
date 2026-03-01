using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductAggregator.Application.Exceptions;

namespace ProductAggregator.Api.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var problemDetails = new ProblemDetails { Instance = httpContext.Request.Path };

        switch (exception)
        {
            case FluentValidation.ValidationException fluentException:
                problemDetails.Title = "One or more validation errors occured";
                problemDetails.Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1";
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Extensions.Add(
                    "errors",
                    fluentException
                        .Errors.GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key.Split('.').Last(),
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        )
                );
                break;

            // case Vogen.ValueObjectValidationException voException:
            //     problemDetails.Title = "One or more validation errors occured";
            //     problemDetails.Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1";
            //     httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            //     problemDetails.Extensions.Add(
            //         "errors",
            //         new Dictionary<string, string[]> { ["value"] = [voException.Message] }
            //     );
            //     break;

            case BusinessRuleException businessRuleException:
                problemDetails.Title = "Business rule violation";
                httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                problemDetails.Detail = businessRuleException.Message;
                break;

            case NotFoundException notFoundException:
                problemDetails.Title = "Resource not found";
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                problemDetails.Detail = notFoundException.Message;
                break;

            default:
                problemDetails.Title = "Internal server error occured";
                break;
        }

        logger.LogError("{ProblemDetailsTitle}", problemDetails.Title);

        problemDetails.Status = httpContext.Response.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
