using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Domain.Entities.Settings;

public class StaffCompanySettings : IRowVersionUser
{
    public Guid StaffId { get; set; }
    public Guid CompanyId { get; set; }
    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }
    public byte[] RowVersion { get; set; }
    
    public Staff Staff { get; set; }
    public Company Company { get; set; }
}
