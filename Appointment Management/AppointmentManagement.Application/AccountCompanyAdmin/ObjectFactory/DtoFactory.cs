using AppointmentManagement.Application.AccountCompanyAdmin.DTOs;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.AccountCompanyAdmin.ObjectFactory;

public class DtoFactory
{
    public static CompanySettingsResponseDto CreateDtoFromEntity(CompanySettings settings)
    {
        return new CompanySettingsResponseDto(settings.VisibleToCustomers);
    }

    public static StaffProfileResponseDto CreateDtoFromEntity(Staff staff, StaffRole role)
    {
        return new StaffProfileResponseDto(staff.Name, staff.Email, staff.Phone, role.Role);
    }
}
