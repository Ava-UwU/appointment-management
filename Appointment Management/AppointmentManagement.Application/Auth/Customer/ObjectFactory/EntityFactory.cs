using AppointmentManagement.Application.Auth.Customer.DTOs;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Application.Auth.Customer.ObjectFactory;

public static class EntityFactory
{
    public static Domain.Entities.Users.Customer CreateProfileFromDto(RegisterRequestDto dto)
    {
        return new Domain.Entities.Users.Customer()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone
        };
    }

    public static CustomerAccountSettings CreateSettingsFromDto(Guid customerId, RegisterRequestDto dto,
        IPasswordService passwordService)
    {
        return new CustomerAccountSettings()
        {
            CustomerId = customerId,
            PassHash = passwordService.Hash(dto.Password),
        };
    }

    public static CustomerAccountSettings CreateDefaultSettings(Guid customerId)
    {
        return new CustomerAccountSettings()
        {
            CustomerId = customerId,
        };
    }
}
