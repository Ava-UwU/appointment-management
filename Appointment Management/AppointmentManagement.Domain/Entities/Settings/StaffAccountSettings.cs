using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Domain.Entities.Settings;

public class StaffAccountSettings : IRowVersionUser
{
    public Guid StaffId { get; set; }
    public string PassHash { get; set; }
    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }
    public bool VisibleToCustomers { get; set; }
    public bool VisibleToCompanies { get; set; }
    public bool CanBeAddedToCompany { get; set; }
    public byte[] RowVersion { get; set; }
    
    public Staff Staff { get; set; }
}
