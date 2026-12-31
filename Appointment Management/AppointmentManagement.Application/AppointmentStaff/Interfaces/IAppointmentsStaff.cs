using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AppointmentStaff.Interfaces;

public interface IAppointmentsStaff
{
    Task<ApiResponse<AppointmentResponseDto[]?>> GetAllAppointments(Guid staffId, Guid? companyId, DateOnly? date,
        CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetPendingAppointments(Guid staffId, Guid? companyId, DateOnly? date,
        CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetConfirmedAppointments(Guid staffId, Guid? companyId, DateOnly? date,
        CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetRejectedBySelfAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledBySelfAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledByCustomerAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledBySystemAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> ConfirmAppointment(Guid staffId, Guid companyId, Guid appointmentId,
        TimeSpan duration, string rowVersion, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> RejectAppointment(Guid staffId, Guid companyId, Guid appointmentId,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> CancelAppointment(Guid staffId, Guid companyId, Guid appointmentId,
        string rowVersion, CancellationToken ct);
}
