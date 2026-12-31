namespace AppointmentManagement.Domain.Entities.Schedules;

public class Timeslot
{
    public Timeslot(Guid scheduleId)
    {
        Id = Guid.NewGuid();
        ScheduleId = scheduleId;
    }

    public Guid Id { get; set; }
    public Guid ScheduleId { get; set; }
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }
}
