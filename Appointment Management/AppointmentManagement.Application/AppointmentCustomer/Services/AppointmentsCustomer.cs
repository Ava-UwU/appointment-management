using AppointmentManagement.Application.AppointmentCustomer.DTOs;
using AppointmentManagement.Application.AppointmentCustomer.Interfaces;
using AppointmentManagement.Application.AppointmentCustomer.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.ResponseDescriptors;
using AppointmentManagement.Application.Repository;

namespace AppointmentManagement.Application.AppointmentCustomer.Services;

public class AppointmentsCustomer : IAppointmentsCustomer
{
    private readonly ICustomerAppointmentsRepository _repo;

    public AppointmentsCustomer(ICustomerAppointmentsRepository repo)
    {
        _repo = repo;
    }

    public async Task<ApiResponse<AppointmentResponseDto?>> GetAppointment(Guid customerId, Guid appointmentId,
        CancellationToken ct)
    {
        var app = await _repo.GetAppointment(customerId, appointmentId, ct);
        if (app == null)
        {
            throw new AppointmentIdNotFound(ResponseAppCodes.AppointmentIdNotFound,
                ResponseDescriptor.AppointmentIdNotFoundMessage(appointmentId));
        }

        var dto = DtoFactory.CreateDtoFromEntity(app);
        return ApiResponse<AppointmentResponseDto?>.Ok(dto);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetAppointments(Guid customerId, Guid? companyId,
        Guid? staffId, CancellationToken ct)
    {
        var apps = await _repo.GetAllAppointments(customerId, companyId, staffId, ct);
        if (apps == null || apps.Length == 0)
            return ApiResponse<AppointmentResponseDto[]?>.Ok([]);

        var dtos = apps.Select(DtoFactory.CreateDtoFromEntity).ToArray();
        return ApiResponse<AppointmentResponseDto[]?>.Ok(dtos);
    }

    public async Task<ApiResponse<AppointmentResponseDto>> RequestAppointment(Guid customerId,
        AppointmentRequestDto dto, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponse<ApiGenericResponse>> CancelAppointment(Guid customerId, Guid appointmentId,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
