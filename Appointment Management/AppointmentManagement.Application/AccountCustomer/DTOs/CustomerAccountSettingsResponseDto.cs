namespace AppointmentManagement.Application.AccountCustomer.DTOs;

public record CustomerAccountSettingsResponseDto
{
    public CustomerAccountSettingsResponseDto(bool sendEmail, bool sendSms, bool showEmail, bool showPhone,
        bool canBeAddedToOrganizations)
    {
        SendEmail = sendEmail;
        SendSms = sendSms;
        ShowEmail = showEmail;
        ShowPhone = showPhone;
        CanBeAddedToOrganizations = canBeAddedToOrganizations;
    }

    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }
    public bool CanBeAddedToOrganizations { get; set; }
}
