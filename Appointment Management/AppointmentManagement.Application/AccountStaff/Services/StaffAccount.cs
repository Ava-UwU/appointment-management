using System.Text.Json;
using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.AccountStaff.Interfaces;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.Services;

public class StaffAccount : IStaffAccount
{
    public Task<ApiResponse<ProfileResponseDto>> GetProfileAsync(Guid staffId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<AccountSettingsResponseDto>> GetAccountSettingsAsync(Guid staffId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid staffId, Guid companyId,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid staffId, JsonDocument dto, string rowVersion,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<AccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid staffId, JsonDocument dto,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<CompanySettingsResponseDto>> UpdateCompanySettingsAsync(Guid staffId, Guid companyId,
        JsonDocument dto, string rowVersion,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid staffId, PasswordUpdateRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
