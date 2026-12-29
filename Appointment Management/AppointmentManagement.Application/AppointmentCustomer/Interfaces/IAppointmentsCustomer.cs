using AppointmentManagement.Application.AppointmentCustomer.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AppointmentCustomer.Interfaces;

public interface IAppointmentsCustomer
{
    Task<ApiResponse<AppointmentResponseDto?>>
        GetAppointment(Guid customerId, Guid appointmentId, CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto[]?>> GetAppointments(Guid customerId, Guid? companyId, Guid? staffId,
        CancellationToken ct);

    Task<ApiResponse<AppointmentResponseDto>> RequestAppointment(Guid customerId, AppointmentRequestDto dto,
        CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> CancelAppointment(Guid customerId, Guid appointmentId, string rowVersion,
        CancellationToken ct);
}
