using AppointmentManagement.Application.Auth.Staff.DTOs;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Application.Auth.Staff.ObjectFactory;

public static class EntityFactory
{
    public static Domain.Entities.Users.Staff CreateProfileFromDto(RegisterRequestDto dto)
    {
        return new Domain.Entities.Users.Staff()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone
        };
    }

    public static StaffAccountSettings CreateSettingsFromDto(Guid staffId, RegisterRequestDto dto,
        IPasswordService passwordService)
    {
        return new StaffAccountSettings()
        {
            StaffId = staffId,
            PassHash = passwordService.Hash(dto.Password)
        };
    }

    public static StaffAccountSettings CreateDefaultSettings(Guid staffId)
    {
        return new StaffAccountSettings()
        {
            StaffId = staffId
        };
    }

    public static StaffCompanySettings CreateDefaultStaffCompanySettings(Guid staffId, Guid companyId)
    {
        return new StaffCompanySettings()
        {
            StaffId = staffId,
            CompanyId = companyId
        };
    }
}
