using Microsoft.AspNetCore.Diagnostics;

namespace Appointment_Management;

public class ApplicationExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApplicationExceptionHandler> _logger;
    private readonly ExceptionDescriptor _descriptor;
    
    public ApplicationExceptionHandler(ILogger<ApplicationExceptionHandler> logger, ExceptionDescriptor descriptor)
    {
        _logger = logger;
        _descriptor = descriptor;
    }
    
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // get http error code from descriptor using exception code
        // get response message from descriptor using exception code
        // log errors
        
        /*var statusCode = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            ForbiddenException => StatusCodes.Status403Forbidden,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            ValidationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        if (statusCode == 500)
        {
            _logger.LogError(
                exception,
                "An unexpected exception occurred.");
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Application exception occurred.");
        }

        context.Response.StatusCode = statusCode;

        var response = ApiResponse<object>.Failed(
            errorCode,
            message);

        await context.Response.WriteAsJsonAsync(
            response,
            cancellationToken);

        return true;*/
        throw new NotImplementedException();
    }
}
