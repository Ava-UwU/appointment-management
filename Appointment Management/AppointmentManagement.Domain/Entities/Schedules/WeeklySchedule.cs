using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Schedules;

public class WeeklySchedule
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid OrganizationStaffId { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }
}
