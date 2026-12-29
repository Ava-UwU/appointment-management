using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Settings;

public class CompanySettings : IRowVersionUser
{
    public Guid CompanyId { get; set; }
    public bool VisibleToCustomers { get; set; }
    public byte[] RowVersion { get; set; }
}
