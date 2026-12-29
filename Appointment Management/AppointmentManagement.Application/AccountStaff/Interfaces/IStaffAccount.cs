using System.Text.Json;
using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.Interfaces;

public interface IStaffAccount
{
    Task<ApiResponse<ProfileResponseDto>> GetProfileAsync(Guid staffId, CancellationToken ct);
    
    Task<ApiResponse<AccountSettingsResponseDto>> GetAccountSettingsAsync(Guid staffId, CancellationToken ct);

    Task<ApiResponse<CompanyProfileResponseDto>> GetCompanyProfileAsync(Guid companyId, CancellationToken ct);
    
    Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid staffId, Guid companyId,
        CancellationToken ct);

    Task<ApiResponse<CompanyProfileResponseDto[]>> GetCompaniesAsync(Guid staffId, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> LeaveCompany(Guid staffId, Guid companyId, CancellationToken ct);

    Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid staffId, JsonDocument dto, string rowVersion,
        CancellationToken ct);

    Task<ApiResponse<AccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid staffId, JsonDocument dto,
        string rowVersion, CancellationToken ct);

    Task<ApiResponse<CompanySettingsResponseDto>> UpdateCompanySettingsAsync(Guid staffId, Guid companyId,
        JsonDocument dto, string rowVersion, CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid staffId, PasswordUpdateRequestDto dto,
        string rowVersion, CancellationToken ct);
}
