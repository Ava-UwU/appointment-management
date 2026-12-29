using System.Text.Json;
using AppointmentManagement.Application.AccountCompanyAdmin.DTOs;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountCompanyAdmin.Interfaces;

public interface ICompanyAdminAccount
{
    Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid adminId, Guid companyId,
        CancellationToken ct);

    Task<ApiResponse<StaffProfileResponseDto[]>> GetStaffProfileAsync(Guid adminId, Guid companyId,
        CancellationToken ct);

    Task<ApiResponse<CompanyProfileResponseDto>> CreateNewCompany(Guid adminId, CreateCompanyRequestDto dto,
        CancellationToken ct);

    Task<ApiResponse<ApiGenericResponse>> DeleteCompany(Guid adminId, Guid companyId, CancellationToken ct);

    Task<ApiResponse<CompanyProfileResponseDto>> UpdateCompanyProfileAsync(Guid adminId, Guid companyId,
        JsonDocument dto, string rowVersion, CancellationToken ct);

    Task<ApiResponse<CompanySettingsResponseDto>> UpdateCompanySettingsAsync(Guid adminId, Guid companyId,
        JsonDocument dto, string rowVersion, CancellationToken ct);

    Task<ApiResponse<StaffProfileResponseDto[]>> AddStaffAsync(Guid adminId, Guid companyId, Guid staffId,
        CancellationToken ct);

    Task<ApiResponse<StaffProfileResponseDto[]>> RemoveStaffAsync(Guid adminId, Guid companyId, Guid staffId,
        CancellationToken ct);

    Task<ApiResponse<StaffProfileResponseDto[]>> SetStaffRoleAsync(Guid adminId, Guid companyId, Guid staffId,
        CompanyRole newRole, string rowVersion, CancellationToken ct);
}
