using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Settings;

public class OrganizationStaffAccountSettings : IRowVersionUser
{
    public Guid OrganizationStaffId { get; set; }
    public string PassHash { get; set; }
    public byte[] RowVersion { get; set; }
}
