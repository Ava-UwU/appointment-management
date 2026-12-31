using AppointmentManagement.Application.AppointmentCustomer.DTOs;
using AppointmentManagement.Application.AppointmentCustomer.Interfaces;
using AppointmentManagement.Application.AppointmentCustomer.ObjectFactory;
using AppointmentManagement.Application.AvailabilityService.Interfaces;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.ObjectFactory;
using AppointmentManagement.Application.Common.ResponseDescriptors;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AppointmentCustomer.Services;

public class AppointmentsCustomer : IAppointmentsCustomer
{
    private readonly ICustomerAppointmentsRepository _repo;
    private readonly IStaffAvailabilityService _staffAvailability;

    public AppointmentsCustomer(ICustomerAppointmentsRepository repo, IStaffAvailabilityService staffAvailability)
    {
        _repo = repo;
        _staffAvailability = staffAvailability;
    }

    public async Task<ApiResponse<AppointmentResponseDto?>> GetAppointment(Guid customerId, Guid appointmentId,
        CancellationToken ct)
    {
        var app = await _repo.GetAppointmentWithDetailsAsync(customerId, appointmentId, ct);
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
        var apps = await _repo.GetAllAppointmentsWithDetailsAsync(customerId, companyId, staffId, ct);
        if (apps == null || apps.Length == 0)
            return ApiResponse<AppointmentResponseDto[]?>.Ok([]);

        var dtos = apps.Select(DtoFactory.CreateDtoFromEntity).ToArray();
        return ApiResponse<AppointmentResponseDto[]?>.Ok(dtos);
    }

    public async Task<ApiResponse<AppointmentResponseDto>> RequestAppointment(Guid customerId,
        AppointmentRequestDto dto, CancellationToken ct)
    {
        var isAvailable = await _staffAvailability.IsTimeslotAvailable(dto.CompanyId, dto.StaffId, dto.Start, ct);
        if (!isAvailable)
        {
            var errors = new[]
            {
                new ApiError(ResponseHttpCodes.GenericOkHttpCode(),
                    ResponseDescriptor.TimeslotUnavailable(dto.CompanyId, dto.StaffId, dto.Start))
            };
            return ApiResponse<AppointmentResponseDto>.Fail(errors);
        }

        var entityInstance = EntityFactory.CreateFromDto(customerId, dto);
        await _repo.AddAppointmentRequestAsync(entityInstance, ct);
        await _repo.SaveAsync(ct);
        var entity = await _repo.GetAppointmentWithDetailsAsync(entityInstance.Id, ct);
        var responseDto = DtoFactory.CreateDtoFromEntity(entity);
        return ApiResponse<AppointmentResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> CancelAppointment(Guid customerId, Guid appointmentId,
        string rowVersion, CancellationToken ct)
    {
        var app = await _repo.GetAppointmentAsync(customerId, appointmentId, ct);
        if (app == null)
        {
            throw new AppointmentIdNotFound(ResponseAppCodes.AppointmentIdNotFound,
                ResponseDescriptor.AppointmentIdNotFoundMessage(appointmentId, customerId));
        }

        if (app.CustomerId != customerId)
        {
            throw new UnauthorizedAppointmentAccess(ResponseAppCodes.UnauthorizedAppointmentAccess,
                ResponseDescriptor.UnauthorizedAppointmentAccess(appointmentId, customerId));
        }

        await _repo.SetOriginalRowVersionAsync(app, rowVersion, ct);
        app.Status = AppointmentStatus.CancelledByCustomer;
        var succeeded = false;
        try
        {
            await _repo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _repo.ReloadEntityAsync(app, ct);
        }

        return ApiResponse<ApiGenericResponse>.Ok(ApiGenericResponse.Ok());
    }
}
