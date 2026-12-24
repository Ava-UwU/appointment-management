using AppointmentManagement.Application.Auth.Staff.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.Auth.Staff.Interfaces;

public interface IStaffAuth
{
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto, CancellationToken ct);
    Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto dto, CancellationToken ct);
}
