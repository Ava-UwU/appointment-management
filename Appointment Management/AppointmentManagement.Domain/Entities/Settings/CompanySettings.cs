using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Settings;

public class CompanySettings : IRowVersionUser
{
    public byte[] RowVersion { get; set; }
}
