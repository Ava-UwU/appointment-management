using AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.Auth.OrganizationStaff.Interfaces;

public interface IOrgStaffAuth
{
    Task<ApiResponse<OrgStaffLoginResponseDto>> LoginAsync(OrgStaffLoginRequestDto dto, CancellationToken ct);
    Task<ApiResponse<OrgStaffRegisterResponseDto>> RegisterAsync(OrgStaffRegisterRequestDto dto, CancellationToken ct);
}
