using System.Text.Json;
using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountCustomer.Interfaces;

public interface ICustomerAccount
{
    Task<ApiResponse<CustomerProfileResponseDto>> GetProfileAsync(Guid customerId, CancellationToken ct);

    Task<ApiResponse<CustomerAccountSettingsResponseDto>>
        GetAccountSettingsAsync(Guid customerId, CancellationToken ct);

    Task<ApiResponse<CustomerProfileResponseDto>> UpdateProfileAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<CustomerAccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid customerId, CustomerPassUpdateRequestDto dto,
        string rowVersion, CancellationToken ct);
}
