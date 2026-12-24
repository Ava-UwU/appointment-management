namespace AppointmentManagement.Application.Common.DTOs;

public class ApiGenericResponse
{
    public ApiGenericResponse(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public string Code { get; set; }
    public string Message { get; set; }
}
