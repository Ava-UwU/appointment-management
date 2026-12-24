namespace AppointmentManagement.Application.AccountCustomer.DTOs;

public record AccountSettingsResponseDto
{
    public AccountSettingsResponseDto(bool sendEmail, bool sendSms, bool showEmail, bool showPhone)
    {
        SendEmail = sendEmail;
        SendSms = sendSms;
        ShowEmail = showEmail;
        ShowPhone = showPhone;
    }

    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }
}
