using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Schedules;

public class WeeklySchTimeSlot : IRowVersionUser
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }
    public byte[] RowVersion { get; set; }
}
