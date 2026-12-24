namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record AccountSettingsResponseDto
{
    public AccountSettingsResponseDto(bool sendEmail, bool sendSms, bool showEmail, bool showPhone,
        bool canBeAddedToCompany)
    {
        SendEmail = sendEmail;
        SendSms = sendSms;
        ShowEmail = showEmail;
        ShowPhone = showPhone;
        CanBeAddedToCompany = canBeAddedToCompany;
    }

    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }
    public bool CanBeAddedToCompany { get; set; }
}
