using System.Net;

namespace AppointmentManagement.Application.Common.Exceptions.Descriptors;

public static class ExceptionDescriptor
{
    public static string AccountNotFoundCode() => HttpStatusCode.NotFound.ToString();

    public static string AccountEmailNotFoundMessage(string email) => $"No account was found with email: {email}";
    
    public static string AccountIdNotFoundMessage(Guid id) => $"No account was found with id: {id}";

    public static string UserSettingNotFoundMessage(Guid accountId) =>
        $"No account setting was found with account id: {accountId}";

    public static string StaffCompanySettingsNotFoundMessage(Guid staffId, Guid companyId) =>
        $"No company settings was found for staff: {staffId} on company: {companyId}";

    public static string InvalidPasswordCode() => HttpStatusCode.Unauthorized.ToString();

    public static string InvalidPasswordMessage() => "Entered password is invalid";

    public static string AccountAlreadyExistsCode() => HttpStatusCode.Conflict.ToString();

    public static string AccountAlreadyExistsMessage() => "An account with the provided email already exists";

    public static string GenericOkStatusCode() => HttpStatusCode.OK.ToString();

    public static string GenericOkMessage() => "Operation successful";
}
