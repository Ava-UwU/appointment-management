using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.Interfaces;

public interface IStaffSchedules
{
    Task<ApiResponse<AvailabilityResponseDto>> GetAvailabilityForDayAsync(Guid staffId, AvailabilityRequestDto dto,
        CancellationToken ct);
    
    Task<ApiResponse<WeeklySchResponseDto[]>> GetWeeklySchAsync(Guid staffId, WeeklySchRequestDto dto,
        CancellationToken ct);

    Task<ApiResponse<WeeklySchResponseDto>> UpdateWeeklySchAsync(Guid staffId, SetWeeklySchRequestDto dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<WeeklySchResponseDto>> AddWeeklySchAsync(Guid staffId, SetWeeklySchRequestDto dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<WeeklySchResponseDto>> RemoveWeeklySchAsync(Guid staffId, RemoveSchRequestDto dto,
        CancellationToken ct);

    Task<ApiResponse<OverrideSchResponseDto[]>> GetOverrideSchAsync(Guid staffId, OverrideSchRequestDto dto,
        CancellationToken ct);

    Task<ApiResponse<OverrideSchResponseDto>> UpdateOverrideSchAsync(Guid staffId, SetOverrideSchRequestDto dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<OverrideSchResponseDto>> AddOverrideSchAsync(Guid staffId, SetOverrideSchRequestDto dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<OverrideSchResponseDto>> RemoveOverrideSchAsync(Guid staffId, RemoveSchRequestDto dto,
        CancellationToken ct);
}
