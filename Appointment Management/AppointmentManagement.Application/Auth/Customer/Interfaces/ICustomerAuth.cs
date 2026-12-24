using AppointmentManagement.Application.Auth.Customer.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.Auth.Customer.Interfaces;

public interface ICustomerAuth
{
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto, CancellationToken ct);
    Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto dto, CancellationToken ct);
}
