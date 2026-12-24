using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Settings;

public class OrganizationAccountSettings : IRowVersionUser
{
    public byte[] RowVersion { get; set; }
}
