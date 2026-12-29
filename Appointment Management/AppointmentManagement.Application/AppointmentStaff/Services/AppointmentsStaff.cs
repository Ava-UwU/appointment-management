using AppointmentManagement.Application.AppointmentStaff.DTOs;
using AppointmentManagement.Application.AppointmentStaff.Interfaces;
using AppointmentManagement.Application.AppointmentStaff.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.ResponseDescriptors;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AppointmentStaff.Services;

public class AppointmentsStaff : IAppointmentsStaff
{
    private readonly IAppointmentRepository _repo;

    public AppointmentsStaff(IAppointmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetAllAppointments(Guid staffId, Guid? companyId,
        CancellationToken ct)
    {
        var apps = await _repo.GetAllAppointments(staffId, companyId, ct);
        if (apps == null)
            return ApiResponse<AppointmentResponseDto[]?>.Ok([]);

        var responseDtos = apps
            .Select(a => DtoFactory.CreateDtoFromEntity(a, a.Customer.Name, a.Company.Name, a.Staff.Name)).ToArray();
        return ApiResponse<AppointmentResponseDto[]?>.Ok(responseDtos);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetPendingAppointments(Guid staffId, Guid? companyId,
        CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, AppointmentStatus.PendingConfirmation, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetConfirmedAppointments(Guid staffId, Guid? companyId,
        CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, AppointmentStatus.Confirmed, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetRejectedBySelfAppointments(Guid staffId,
        Guid? companyId, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, AppointmentStatus.RejectedByStaff, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledBySelfAppointments(Guid staffId,
        Guid? companyId, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, AppointmentStatus.CancelledByStaff, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledByCustomerAppointments(Guid staffId,
        Guid? companyId, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, AppointmentStatus.CancelledByCustomer, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledBySystemAppointments(Guid staffId,
        Guid? companyId, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, AppointmentStatus.CancelledBySystem, ct);
    }

    public async Task<ApiResponse<ApiGenericResponse>> ConfirmAppointment(Guid staffId, Guid companyId,
        Guid appointmentId, string rowVersion, CancellationToken ct)
    {
        await SetAppointmentStatusAsync(staffId, companyId, appointmentId, AppointmentStatus.Confirmed, rowVersion, ct);
        return OkResponse();
    }

    public async Task<ApiResponse<ApiGenericResponse>> RejectAppointment(Guid staffId, Guid companyId,
        Guid appointmentId, string rowVersion, CancellationToken ct)
    {
        await SetAppointmentStatusAsync(staffId, companyId, appointmentId, AppointmentStatus.RejectedByStaff,
            rowVersion, ct);
        return OkResponse();
    }

    public async Task<ApiResponse<ApiGenericResponse>> CancelAppointment(Guid staffId, Guid companyId,
        Guid appointmentId, string rowVersion, CancellationToken ct)
    {
        await SetAppointmentStatusAsync(staffId, companyId, appointmentId, AppointmentStatus.CancelledByStaff,
            rowVersion, ct);
        return OkResponse();
    }

    private async Task<ApiResponse<AppointmentResponseDto[]?>> GetAppointmentsAsync(Guid staffId, Guid? companyId,
        AppointmentStatus targetStatus, CancellationToken ct)
    {
        var apps = await _repo.GetAppointments(staffId, companyId, targetStatus, ct);
        if (apps == null)
            return ApiResponse<AppointmentResponseDto[]?>.Ok([]);

        var responseDtos = apps
            .Select(a => DtoFactory.CreateDtoFromEntity(a, a.Customer.Name, a.Company.Name, a.Staff.Name)).ToArray();
        return ApiResponse<AppointmentResponseDto[]?>.Ok(responseDtos);
    }

    private async Task SetAppointmentStatusAsync(Guid staffId, Guid companyId, Guid appointmentId,
        AppointmentStatus targetStatus, string rowVersion, CancellationToken ct)
    {
        var app = await _repo.GetAppointment(appointmentId, ct);
        if (app == null)
        {
            throw new AppointmentIdNotFound(ResponseAppCodes.AppointmentIdNotFound,
                ResponseDescriptor.AppointmentIdNotFoundMessage(staffId, companyId, appointmentId));
        }

        await _repo.SetOriginalRowVersionAsync(app, rowVersion, ct);
        app.Status = targetStatus;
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
    }

    private ApiResponse<ApiGenericResponse> OkResponse()
    {
        return ApiResponse<ApiGenericResponse>.Ok(new ApiGenericResponse(ResponseHttpCodes.GenericOkHttpCode(),
            ResponseDescriptor.GenericOkMessage()));
    }
}
