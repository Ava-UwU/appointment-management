namespace AppointmentManagement.Application.Common.Exceptions;

public class UserAccountSettingNotFound : ApplicationException
{
    public UserAccountSettingNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
