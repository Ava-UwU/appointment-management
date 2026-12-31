using AppointmentManagement.Application.AccountCompanyAdmin.DTOs;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountCompanyAdmin.ObjectFactory;

public static class EntityFactory
{
    public static Company CreateCompanyEntityFromDto(CreateCompanyRequestDto dto)
    {
        return new Company()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static CompanySettings CreateDefaultCompanySettingsEntity(Guid companyId)
    {
        return new CompanySettings()
        {
            CompanyId = companyId,
        };
    }

    public static StaffRole CreateRoleEntity(Guid staffId, Guid companyId, CompanyRole role)
    {
        return new StaffRole()
        {
            StaffId = staffId,
            CompanyId = companyId,
            Role = role
        };
    }
}
