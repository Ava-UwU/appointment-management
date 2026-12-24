using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Users;

public class Customer : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public byte[] RowVersion { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
