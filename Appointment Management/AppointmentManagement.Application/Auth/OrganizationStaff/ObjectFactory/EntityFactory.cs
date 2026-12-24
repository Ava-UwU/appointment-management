using AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Application.Auth.OrganizationStaff.ObjectFactory;

public static class EntityFactory
{
    public static Domain.Entities.Users.OrganizationStaff CreateProfileFromDto(OrgStaffRegisterRequestDto dto)
    {
        return new Domain.Entities.Users.OrganizationStaff()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone
        };
    }

    public static OrganizationStaffAccountSettings CreateSettingsFromDto(Guid orgStaffId,
        OrgStaffRegisterRequestDto dto, IPasswordService passwordService)
    {
        return new OrganizationStaffAccountSettings()
        {
            OrganizationStaffId = orgStaffId,
            PassHash = passwordService.Hash(dto.Password)
        };
    }
}
