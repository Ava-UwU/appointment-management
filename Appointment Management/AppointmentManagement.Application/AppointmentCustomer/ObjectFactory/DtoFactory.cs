using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Entities.Appointments;

namespace AppointmentManagement.Application.AppointmentCustomer.ObjectFactory;

public static class DtoFactory
{
    public static AppointmentResponseDto CreateDtoFromEntity(Appointment entity)
    {
        return new AppointmentResponseDto(entity.Id, entity.Title, entity.Description, entity.Customer.Name,
            entity.Company.Name, entity.Staff.Name, new DateTimePairDto(entity.Start, entity.End), entity.Status);
    }
}
