namespace AppointmentManagement.Application.Common.Exceptions;

public class CompanyIdNotFound : ApplicationException
{
    public CompanyIdNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
