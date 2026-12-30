using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Common.ResponseDescriptors;

public static class ResponseDescriptor
{
    public static string GenericOkMessage() => "Operation successful";

    public static string AccountEmailNotFoundMessage(string email) => $"No account was found with email: {email}";

    public static string AccountIdNotFoundMessage(Guid id) => $"No account was found with id: {id}";

    public static string UserSettingNotFoundMessage(Guid accountId) =>
        $"No account setting was found with account id: {accountId}";

    public static string StaffCompanySettingsNotFoundMessage(Guid staffId, Guid companyId) =>
        $"No company settings was found for staff: {staffId} on company: {companyId}";

    public static string CompanyWithIdNotFound(Guid companyId) => $"No company was found with id: {companyId}";

    public static string StaffCompanyRoleNotFound(Guid staffId, Guid companyId) =>
        $"No role data found for staff: {staffId} on company: {companyId}";

    public static string InvalidPasswordMessage() => "Entered password is invalid";

    public static string AccountAlreadyExistsMessage() => "An account with the provided email already exists";

    public static string CompanyRoleNotAuthorizedForAction(CompanyRole role) =>
        $"Company staff with role: {role}, can not do this action";

    public static string CompanySettingsNotFoundMessage(Guid companyId) =>
        $"No settings found for company with id: {companyId}";

    public static string AccountAlreadyCompanyMember(Guid staffId, Guid companyId) =>
        $"Account with id: {staffId}, is already a member of company with id: {companyId}";

    public static string AppointmentIdNotFoundMessage(Guid staffId, Guid companyId, Guid appointmentId) =>
        $"No appointment was found with id: {appointmentId}, company id: {companyId}, staff id: {staffId}";
    
    public static string AppointmentIdNotFoundMessage(Guid appointmentId) =>
        $"No appointment was found with id: {appointmentId}";

    public static string AppointmentIdNotFoundMessage(Guid appointmentId, Guid customerId) =>
        $"No appointment was found with id: {appointmentId}, for customer: {customerId}";
    
    public static string UnauthorizedAppointmentAccess(Guid appointmentId, Guid customerId) =>
        $"Id data of appointment with id: {appointmentId}, is incorrect, customer id is invalid. customer id: {customerId}";
    
    public static string UnauthorizedAppointmentAccess(Guid appointmentId, Guid staffId, Guid companyId) =>
        $"Id data of appointment with id: {appointmentId}, is incorrect, staff id or company id are invalid. staff id: {staffId}, company id: {companyId}";

    public static string TimeslotUnavailable(Guid companyId, Guid staffId, DateTime start) =>
        $"Requested time: {start.ToShortTimeString()} on {start.ToShortDateString()}, is not available for company: {companyId}, staff: {staffId}";
}
