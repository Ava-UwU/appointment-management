using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.AccountCustomer.ObjectFactory;

public static class DtoFactory
{
    public static ProfileResponseDto CreateDtoFromEntity(Customer entity)
    {
        return new ProfileResponseDto(entity.Name, entity.Email, entity.Phone);
    }

    public static AccountSettingsResponseDto CreateDtoFromEntity(CustomerAccountSettings entity)
    {
        return new AccountSettingsResponseDto(entity.SendEmail, entity.SendSms, entity.ShowEmail,
            entity.ShowPhone);
    }
}
