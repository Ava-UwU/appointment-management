using System.Text.Json;
using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountCustomer.Interfaces;

public interface ICustomerAccount
{
    Task<ApiResponse<ProfileResponseDto>> GetProfileAsync(Guid customerId, CancellationToken ct);

    Task<ApiResponse<AccountSettingsResponseDto>>
        GetAccountSettingsAsync(Guid customerId, CancellationToken ct);

    Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<AccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid customerId, PasswordUpdateRequestDto dto,
        string rowVersion, CancellationToken ct);
}
