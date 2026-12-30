using AppointmentManagement.Application.AppointmentCustomer.DTOs;
using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AppointmentCustomer.ObjectFactory;

public static class EntityFactory
{
    public static Appointment CreateFromDto(Guid customerId, AppointmentRequestDto dto)
    {
        return new Appointment()
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CompanyId = dto.CompanyId,
            StaffId = dto.StaffId,
            Title = dto.Title,
            Description = dto.Description,
            Start = dto.Start,
            Status = AppointmentStatus.PendingConfirmation
        };
    }
}
