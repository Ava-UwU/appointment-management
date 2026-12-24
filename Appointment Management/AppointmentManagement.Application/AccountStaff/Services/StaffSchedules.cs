using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.AccountStaff.Interfaces;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.Services;

public class StaffSchedules : IStaffSchedules
{
    public Task<ApiResponse<AvailabilityResponseDto[]>> GetAvailabilityForDayAsync(Guid staffId,
        AvailabilityRequestDto dto, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<WeeklySchResponseDto[]>> GetWeeklySchAsync(Guid staffId, WeeklySchRequestDto dto,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<WeeklySchResponseDto>> UpdateWeeklySchAsync(Guid staffId, SetWeeklySchRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<WeeklySchResponseDto>> AddWeeklySchAsync(Guid staffId, SetWeeklySchRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<WeeklySchResponseDto>> RemoveWeeklySchAsync(Guid staffId, RemoveSchRequestDto dto,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<OverrideSchResponseDto[]>> GetOverrideSchAsync(Guid staffId, OverrideSchRequestDto dto,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<OverrideSchResponseDto>> UpdateOverrideSchAsync(Guid staffId, SetOverrideSchRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<OverrideSchResponseDto>> AddOverrideSchAsync(Guid staffId, SetOverrideSchRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<OverrideSchResponseDto>> RemoveOverrideSchAsync(Guid staffId, RemoveSchRequestDto dto,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
