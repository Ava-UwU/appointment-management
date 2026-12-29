using System.Net;

namespace AppointmentManagement.Application.Common.ResponseDescriptors;

public static class ResponseHttpCodes
{
    public static string GenericOkHttpCode() => HttpStatusCode.OK.ToString();
    public static string ResourceAlreadyExistsHttpCode() => HttpStatusCode.Conflict.ToString();
    public static string ResourceNotFoundHttpCode() => HttpStatusCode.NotFound.ToString();
    public static string UnauthorizedHttpCode() => HttpStatusCode.Unauthorized.ToString();
    public static string InvalidPasswordHttpCode() => HttpStatusCode.Unauthorized.ToString();
}
