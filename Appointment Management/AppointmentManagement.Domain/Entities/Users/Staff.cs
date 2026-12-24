using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Schedules;

namespace AppointmentManagement.Domain.Entities.Users;

public class Staff : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public byte[] RowVersion { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<WeeklySchTimeSlot> WeeklySchedules { get; set; } = new List<WeeklySchTimeSlot>();
    public ICollection<OverrideSchTimeSlot> OverrideSchedules { get; set; } = new List<OverrideSchTimeSlot>();
}
