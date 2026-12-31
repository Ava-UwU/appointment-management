using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Appointments;

namespace AppointmentManagement.Application.Repository;

public interface ICustomerAppointmentsRepository : IBaseRepository
{
    Task<Appointment?> GetAppointmentAsync(Guid appointmentId, CancellationToken ct);
    
    Task<Appointment?> GetAppointmentWithDetailsAsync(Guid appointmentId, CancellationToken ct);
    
    Task<Appointment?> GetAppointmentAsync(Guid customerId, Guid appointmentId, CancellationToken ct);

    Task<Appointment?> GetAppointmentWithDetailsAsync(Guid customerId, Guid appointmentId, CancellationToken ct);

    Task<Appointment[]?> GetAllAppointmentsAsync(Guid customerId, Guid? companyId, Guid? staffId, CancellationToken ct);

    Task<Appointment[]?> GetAllAppointmentsWithDetailsAsync(Guid customerId, Guid? companyId, Guid? staffId,
        CancellationToken ct);

    Task AddAppointmentRequestAsync(Appointment entity, CancellationToken ct);
}
