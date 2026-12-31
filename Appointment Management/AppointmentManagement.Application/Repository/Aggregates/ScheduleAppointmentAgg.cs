using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Entities.Schedules;

namespace AppointmentManagement.Application.Repository.Aggregates;

public record ScheduleAppointmentAgg
{
    public ScheduleAppointmentAgg(WeeklySchedule? weeklySchedule, OverrideSchedule? overrideSchedule,
        Appointment?[]? appointments)
    {
        WeeklySchedule = weeklySchedule;
        OverrideSchedule = overrideSchedule;
        Appointments = appointments;
    }

    public WeeklySchedule? WeeklySchedule { get; init; }
    public OverrideSchedule? OverrideSchedule { get; init; }
    public Appointment?[]? Appointments { get; init; }
}
