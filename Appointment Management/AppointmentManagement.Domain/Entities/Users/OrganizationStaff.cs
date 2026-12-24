using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Schedules;

namespace AppointmentManagement.Domain.Entities.Users;

public class OrganizationStaff : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public byte[] RowVersion { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<WeeklySchedule> WeeklySchedules { get; set; } = new List<WeeklySchedule>();
    public ICollection<OverrideSchedule> OverrideSchedules { get; set; } = new List<OverrideSchedule>();
}
