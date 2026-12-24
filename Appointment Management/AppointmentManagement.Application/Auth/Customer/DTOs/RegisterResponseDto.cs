namespace AppointmentManagement.Application.Auth.Customer.DTOs;

public record RegisterResponseDto
{
    public RegisterResponseDto(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
