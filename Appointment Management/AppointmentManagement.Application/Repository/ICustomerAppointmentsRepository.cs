using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Appointments;

namespace AppointmentManagement.Application.Repository;

public interface ICustomerAppointmentsRepository : IBaseRepository
{
    Task<Appointment?> GetAppointment(Guid customerId, Guid appointmentId, CancellationToken ct);
    Task<Appointment[]?> GetAllAppointments(Guid customerId, Guid? companyId, Guid? staffId, CancellationToken ct);
    Task AddAppointmentRequest(Appointment entity, CancellationToken ct);
}
