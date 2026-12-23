namespace AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;

public record OrgStaffRegisterResponseDto
{
    public OrgStaffRegisterResponseDto(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
