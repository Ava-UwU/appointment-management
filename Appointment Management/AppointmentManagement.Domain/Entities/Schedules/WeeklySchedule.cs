using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Schedules;

public class WeeklySchedule : IRowVersionUser
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public DayOfWeek WeekDay { get; set; }
    public bool OffDay { get; set; }
    public byte[] RowVersion { get; set; }

    public ICollection<TimeSlot> Slots { get; set; } = [];
}
