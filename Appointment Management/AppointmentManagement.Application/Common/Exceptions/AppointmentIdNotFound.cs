namespace AppointmentManagement.Application.Common.Exceptions;

public class AppointmentIdNotFound : ApplicationException
{
    public AppointmentIdNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
