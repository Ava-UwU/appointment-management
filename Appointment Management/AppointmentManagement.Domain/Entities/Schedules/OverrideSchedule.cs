using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Schedules;

public class OverrideSchedule : IRowVersionUser
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public bool OffDay { get; set; }
    public DateOnly Date { get; set; }
    public byte[] RowVersion { get; set; }

    public ICollection<TimeSlot> Slots { get; set; } = [];
}
