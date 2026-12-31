using AppointmentManagement.Application.Repository.Aggregates;
using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Repository;

public interface IStaffSchAppointmentRepository : IBaseRepository
{
    Task<ScheduleAppointmentAgg?> GetScheduleAppointmentAsync(Guid staffId, Guid companyId, DateOnly date,
        AppointmentStatus status, CancellationToken ct);
    
    Task<ScheduleAppointmentAgg[]?> GetScheduleAppointmentAsync(Guid staffId, Guid companyId, DateOnly[] dates,
        AppointmentStatus status, CancellationToken ct);
}
