namespace AppointmentManagement.Application.Common.Exceptions;

public class UserAccountIdNotFound : ApplicationException
{
    public UserAccountIdNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
