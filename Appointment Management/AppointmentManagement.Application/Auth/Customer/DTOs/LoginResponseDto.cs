namespace AppointmentManagement.Application.Auth.Customer.DTOs;

public record LoginResponseDto
{
    public LoginResponseDto(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
