namespace AppointmentManagement.Application.Common.Exceptions;

public class UserAccountSettingNotFound : ApplicationException
{
    public UserAccountSettingNotFound(string message) : base(message)
    {
    }
}
