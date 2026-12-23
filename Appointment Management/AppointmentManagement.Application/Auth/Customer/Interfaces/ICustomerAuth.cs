using AppointmentManagement.Application.Auth.Customer.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.Auth.Customer.Interfaces;

public interface ICustomerAuth
{
    Task<ApiResponse<CustomerLoginResponseDto>> LoginAsync(CustomerLoginRequestDto dto, CancellationToken ct);
    Task<ApiResponse<CustomerRegisterResponseDto>> RegisterAsync(CustomerRegisterRequestDto dto, CancellationToken ct);
}
