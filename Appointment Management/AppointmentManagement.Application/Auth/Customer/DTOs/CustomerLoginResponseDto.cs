namespace AppointmentManagement.Application.Auth.Customer.DTOs;

public record CustomerLoginResponseDto
{
    public CustomerLoginResponseDto(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}
