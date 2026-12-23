namespace AppointmentManagement.Application.Common.DTOs;

public class ApiError
{
    public string Message { get; set; }
    public string Code { get; set; }

    public ApiError(string code, string message)
    {
        Code = code;
        Message = message;
    }
}
