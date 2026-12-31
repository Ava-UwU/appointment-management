using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Domain.Entities.Users;

public class Staff : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public byte[] RowVersion { get; set; }
    
    public StaffAccountSettings Settings { get; set; }
}
