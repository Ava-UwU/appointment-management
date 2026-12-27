namespace AppointmentManagement.Domain.Entities.Schedules;

public class TimeSlot
{
    public Guid ScheduleId { get; set; }
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }
}
