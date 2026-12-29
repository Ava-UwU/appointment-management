namespace AppointmentManagement.Application.Common.Exceptions;

public class CompanySettingsNotFound : ApplicationException
{
    public CompanySettingsNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
