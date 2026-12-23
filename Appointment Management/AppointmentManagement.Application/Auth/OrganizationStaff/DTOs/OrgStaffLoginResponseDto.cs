namespace AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;

public record OrgStaffLoginResponseDto
{
    public OrgStaffLoginResponseDto(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
