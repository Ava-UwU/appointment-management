using AppointmentManagement.Application.Repository.Repositories.Base;
using AppointmentManagement.Domain.Entities.Schedules;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Repository.Repositories;

public interface IStaffSchRepository : IBaseRepository
{
    Task<WeeklySchedule?> GetWeeklySchAsync(Guid staffId, Guid companyId, WeekDay weekDay, CancellationToken ct);

    Task<WeeklySchedule[]?> GetWeeklySchArrAsync(Guid staffId, Guid companyId, WeekDay[] weekDays,
        CancellationToken ct);

    Task<WeeklySchedule[]?> GetWeeklySchAllAsync(Guid staffId, Guid companyId, CancellationToken ct);

    Task<OverrideSchedule?> GetOverrideSchAsync(Guid staffId, Guid companyId, DateOnly date, CancellationToken ct);
    
    Task<OverrideSchedule[]?> GetOverrideSchAsync(Guid staffId, Guid companyId, DateOnly[] dates,
        CancellationToken ct);

    Task AddWeeklyScheduleAsync(WeeklySchedule sch, CancellationToken ct);
    
    Task AddOverrideScheduleAsync(OverrideSchedule sch, CancellationToken ct);
    
    Task AddTimeslotsAsync(ICollection<TimeSlot> slots, CancellationToken ct);
    
    Task RemoveTimeslotsAsync(ICollection<TimeSlot> slots, CancellationToken ct);
}
