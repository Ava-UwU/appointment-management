using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Schedules;

public class OverrideSchTimeSlot : IRowVersionUser
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public bool OffDay { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public byte[] RowVersion { get; set; }
}
