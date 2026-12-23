namespace AppointmentManagement.Domain.Entities.Schedules;

public class OverrideSchedule
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid OrganizationStaffId { get; set; }
    public bool OffDay { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}
