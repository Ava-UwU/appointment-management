namespace AppointmentManagement.Application.Common.Exceptions;

public class ApplicationException : Exception
{
    public readonly string ExceptionCode;
    public readonly string? Details;

    protected ApplicationException(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(message, innerException)
    {
        ExceptionCode = exceptionCode;
        Details = details;
    }
}
