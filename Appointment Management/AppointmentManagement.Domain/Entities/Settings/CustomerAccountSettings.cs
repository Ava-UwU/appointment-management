using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Settings;

public class CustomerAccountSettings : IRowVersionUser
{
    public Guid CustomerId { get; set; }
    public string PassHash { get; set; }
    public bool SendEmail { get; set; }
    public bool SendSms { get; set; }
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }
    public bool CanBeAddedToOrganizations { get; set; }
    public byte[] RowVersion { get; set; }
}
