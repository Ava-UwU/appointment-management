namespace AppointmentManagement.Application.Common.Exceptions;

public class StaffCompanyRoleNotFound : ApplicationException
{
    public StaffCompanyRoleNotFound(string exceptionCode, string message, string? details = null,
        Exception? innerException = null) : base(exceptionCode, message, details, innerException)
    {
    }
}
