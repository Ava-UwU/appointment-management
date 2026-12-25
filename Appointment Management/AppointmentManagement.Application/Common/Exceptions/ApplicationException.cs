namespace AppointmentManagement.Application.Common.Exceptions;

public class ApplicationException : Exception
{
    protected ApplicationException(string message) : base(message)
    {
    }
}
