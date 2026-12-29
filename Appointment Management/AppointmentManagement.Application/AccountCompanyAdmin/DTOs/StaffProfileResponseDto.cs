using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountCompanyAdmin.DTOs;

public record StaffProfileResponseDto
{
    public StaffProfileResponseDto(string name, string email, string phone, CompanyRole role)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Role = role;
    }

    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public CompanyRole Role { get; set; }
}
