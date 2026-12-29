namespace AppointmentManagement.Application.AccountCompanyAdmin.DTOs;

public record CompanySettingsResponseDto
{
    public CompanySettingsResponseDto(bool visibleToCustomers)
    {
        VisibleToCustomers = visibleToCustomers;
    }

    public bool VisibleToCustomers { get; set; }
}
