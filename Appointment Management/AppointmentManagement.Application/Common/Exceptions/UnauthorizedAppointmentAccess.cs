namespace AppointmentManagement.Application.Common.Exceptions;

public class UnauthorizedAppointmentAccess : ApplicationException
{
    public UnauthorizedAppointmentAccess(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
