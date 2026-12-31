using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Domain.Entities.Users;

public class Customer : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public byte[] RowVersion { get; set; }
    
    public CustomerAccountSettings Settings { get; set; }
}
