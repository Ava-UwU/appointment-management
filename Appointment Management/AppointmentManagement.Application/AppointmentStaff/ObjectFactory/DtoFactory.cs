using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Entities.Appointments;

namespace AppointmentManagement.Application.AppointmentStaff.ObjectFactory;

public static class DtoFactory
{
    public static AppointmentResponseDto CreateDtoFromEntity(Appointment entity, string customerName,
        string companyName, string staffName)
    {
        return new AppointmentResponseDto(entity.Id, entity.Title, entity.Description, customerName, companyName,
            staffName, new DateTimePairDto(entity.Start, entity.End), entity.Status);
    }
}
