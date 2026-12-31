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
    private readonly IStaffAppointmentsRepository _repo;

    public AppointmentsStaff(IStaffAppointmentsRepository repo)
    {
        _repo = repo;
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetAllAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct)
    {
        var apps = await _repo.GetAllAppointments(staffId, companyId, date, ct);
        if (apps == null || apps.Length == 0)
            return ApiResponse<AppointmentResponseDto[]?>.Ok([]);

        var responseDtos = apps
            .Select(a => DtoFactory.CreateDtoFromEntity(a, a.Customer.Name, a.Company.Name, a.Staff.Name)).ToArray();
        return ApiResponse<AppointmentResponseDto[]?>.Ok(responseDtos);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetPendingAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, date, AppointmentStatus.PendingConfirmation, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetConfirmedAppointments(Guid staffId, Guid? companyId,
        DateOnly? date, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, date, AppointmentStatus.Confirmed, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetRejectedBySelfAppointments(Guid staffId,
        Guid? companyId, DateOnly? date, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, date, AppointmentStatus.RejectedByStaff, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledBySelfAppointments(Guid staffId,
        Guid? companyId, DateOnly? date, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, date, AppointmentStatus.CancelledByStaff, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledByCustomerAppointments(Guid staffId,
        Guid? companyId, DateOnly? date, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, date, AppointmentStatus.CancelledByCustomer, ct);
    }

    public async Task<ApiResponse<AppointmentResponseDto[]?>> GetCancelledBySystemAppointments(Guid staffId,
        Guid? companyId, DateOnly? date, CancellationToken ct)
    {
        return await GetAppointmentsAsync(staffId, companyId, date, AppointmentStatus.CancelledBySystem, ct);
    }

    public async Task<ApiResponse<ApiGenericResponse>> ConfirmAppointment(Guid staffId, Guid companyId,
        Guid appointmentId, TimeSpan duration, string rowVersion, CancellationToken ct)
    {
        await SetAppointmentStateAsync(staffId, companyId, appointmentId, AppointmentStatus.Confirmed, duration,
            rowVersion, ct);
        return ApiResponse<ApiGenericResponse>.Ok(ApiGenericResponse.Ok());
    }

    public async Task<ApiResponse<ApiGenericResponse>> RejectAppointment(Guid staffId, Guid companyId,
        Guid appointmentId, string rowVersion, CancellationToken ct)
    {
        await SetAppointmentStateAsync(staffId, companyId, appointmentId, AppointmentStatus.RejectedByStaff, null,
            rowVersion, ct);
        return ApiResponse<ApiGenericResponse>.Ok(ApiGenericResponse.Ok());
    }

    public async Task<ApiResponse<ApiGenericResponse>> CancelAppointment(Guid staffId, Guid companyId,
        Guid appointmentId, string rowVersion, CancellationToken ct)
    {
        await SetAppointmentStateAsync(staffId, companyId, appointmentId, AppointmentStatus.CancelledByStaff, null,
            rowVersion, ct);
        return ApiResponse<ApiGenericResponse>.Ok(ApiGenericResponse.Ok());
    }

    private async Task<ApiResponse<AppointmentResponseDto[]?>> GetAppointmentsAsync(Guid staffId, Guid? companyId,
        DateOnly? date, AppointmentStatus targetStatus, CancellationToken ct)
    {
        var apps = await _repo.GetAppointmentsWithStatus(staffId, companyId, date, targetStatus, ct);
        if (apps == null || apps.Length == 0)
            return ApiResponse<AppointmentResponseDto[]?>.Ok([]);

        var responseDtos = apps
            .Select(a => DtoFactory.CreateDtoFromEntity(a, a.Customer.Name, a.Company.Name, a.Staff.Name)).ToArray();
        return ApiResponse<AppointmentResponseDto[]?>.Ok(responseDtos);
    }

    private async Task SetAppointmentStateAsync(Guid staffId, Guid companyId, Guid appointmentId,
        AppointmentStatus targetStatus, TimeSpan? duration, string rowVersion, CancellationToken ct)
    {
        var app = await _repo.GetAppointment(appointmentId, ct);
        if (app == null)
        {
            throw new AppointmentIdNotFound(ResponseAppCodes.AppointmentIdNotFound,
                ResponseDescriptor.AppointmentIdNotFoundMessage(staffId, companyId, appointmentId));
        }

        if (app.CompanyId != companyId || app.StaffId != staffId)
        {
            throw new UnauthorizedAppointmentAccess(ResponseAppCodes.UnauthorizedAppointmentAccess,
                ResponseDescriptor.UnauthorizedAppointmentAccess(appointmentId, staffId, companyId));
        }

        await _repo.SetOriginalRowVersionAsync(app, rowVersion, ct);
        app.Status = targetStatus;
        if (duration.HasValue)
            app.End = app.Start.Add(duration.Value);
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
}
