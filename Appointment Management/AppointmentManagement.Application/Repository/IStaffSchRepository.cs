using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Schedules;

namespace AppointmentManagement.Application.Repository;

public interface IStaffSchRepository : IBaseRepository
{
    Task<WeeklySchedule?> GetWeeklySchAsync(Guid staffId, Guid companyId, DayOfWeek weekDay, CancellationToken ct);

    Task<WeeklySchedule?> GetWeeklySchWithTimeslotsAsync(Guid staffId, Guid companyId, DayOfWeek weekDay,
        CancellationToken ct);

    Task<WeeklySchedule[]?> GetWeeklySchArrAsync(Guid staffId, Guid companyId, DayOfWeek[] weekDays,
        CancellationToken ct);
    
    Task<WeeklySchedule[]?> GetWeeklySchArrWithTimeslotsAsync(Guid staffId, Guid companyId, DayOfWeek[] weekDays,
        CancellationToken ct);

    Task<WeeklySchedule[]?> GetWeeklySchAllAsync(Guid staffId, Guid companyId, CancellationToken ct);
    
    Task<WeeklySchedule[]?> GetWeeklySchAllWithTimeslotsAsync(Guid staffId, Guid companyId, CancellationToken ct);

    Task<OverrideSchedule?> GetOverrideSchAsync(Guid staffId, Guid companyId, DateOnly date, CancellationToken ct);

    Task<OverrideSchedule?> GetOverrideSchWithTimeslotsAsync(Guid staffId, Guid companyId, DateOnly date,
        CancellationToken ct);
    
    Task<OverrideSchedule[]?> GetOverrideSchAsync(Guid staffId, Guid companyId, DateOnly[] dates,
        CancellationToken ct);
    
    Task<OverrideSchedule[]?> GetOverrideSchWithTimeslotsAsync(Guid staffId, Guid companyId, DateOnly[] dates,
        CancellationToken ct);

    Task AddWeeklyScheduleAsync(WeeklySchedule sch, CancellationToken ct);
    
    Task AddOverrideScheduleAsync(OverrideSchedule sch, CancellationToken ct);
    
    Task AddTimeslotsAsync(ICollection<TimeSlot> slots, CancellationToken ct);
    
    Task RemoveTimeslotsAsync(ICollection<TimeSlot> slots, CancellationToken ct);
}
