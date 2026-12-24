using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Schedules;

public class OverrideSchedule : IRowVersionUser
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid OrganizationStaffId { get; set; }
    public bool OffDay { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public byte[] RowVersion { get; set; }
}
