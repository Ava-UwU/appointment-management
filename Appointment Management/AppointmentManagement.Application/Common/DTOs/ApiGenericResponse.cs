using AppointmentManagement.Application.Common.ResponseDescriptors;

namespace AppointmentManagement.Application.Common.DTOs;

public class ApiGenericResponse
{
    public ApiGenericResponse(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public static ApiGenericResponse Ok() =>
        new(ResponseHttpCodes.GenericOkHttpCode(), ResponseDescriptor.GenericOkMessage());

    public string Code { get; set; }
    public string Message { get; set; }
}
