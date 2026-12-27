namespace AppointmentManagement.Application.Common.Exceptions;

public class StaffCompanySettingsNotFound : ApplicationException
{
    public StaffCompanySettingsNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
