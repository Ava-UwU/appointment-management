using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.AccountCustomer.ObjectFactory;

public static class DtoFactory
{
    public static CustomerProfileResponseDto CreateDtoFromEntity(Customer entity)
    {
        return new CustomerProfileResponseDto(entity.Name, entity.Email, entity.Phone);
    }

    public static CustomerAccountSettingsResponseDto CreateDtoFromEntity(CustomerAccountSettings entity)
    {
        return new CustomerAccountSettingsResponseDto(entity.SendEmail, entity.SendSms, entity.ShowEmail,
            entity.ShowPhone, entity.CanBeAddedToOrganizations);
    }
}
