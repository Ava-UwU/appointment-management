using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Repository;

public interface IStaffAppointmentsRepository : IBaseRepository
{
    Task<Appointment?> GetAppointment(Guid appointmentId, CancellationToken ct);
    
    Task<Appointment[]?> GetAppointments(Guid staffId, Guid? companyId, AppointmentStatus status, CancellationToken ct);

    Task<Appointment[]?> GetAllAppointments(Guid staffId, Guid? companyId, CancellationToken ct);
}
