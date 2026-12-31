using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Companies;

namespace AppointmentManagement.Domain.Entities.Settings;

public class CompanySettings : IRowVersionUser
{
    public Guid CompanyId { get; set; }
    public bool VisibleToCustomers { get; set; }
    public byte[] RowVersion { get; set; }
    
    public Company Company { get; set; }
}
