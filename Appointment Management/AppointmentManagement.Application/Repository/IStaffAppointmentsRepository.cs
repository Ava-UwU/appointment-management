using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Repository;

public interface IStaffAppointmentsRepository : IBaseRepository
{
    Task<Appointment?> GetAppointment(Guid appointmentId, CancellationToken ct);

    Task<Appointment[]?> GetAppointmentsWithStatus(Guid staffId, Guid? companyId, DateOnly? date,
        AppointmentStatus status, CancellationToken ct);
    
    Task<Appointment[]?> GetAppointmentsWithStatus(Guid staffId, Guid? companyId, DateOnly[]? dates,
        AppointmentStatus status, CancellationToken ct);

    Task<Appointment[]?> GetAllAppointments(Guid staffId, Guid? companyId, DateOnly? date, CancellationToken ct);
    
    Task<Appointment[]?> GetAllAppointments(Guid staffId, Guid? companyId, DateOnly[]? dates, CancellationToken ct);
}
