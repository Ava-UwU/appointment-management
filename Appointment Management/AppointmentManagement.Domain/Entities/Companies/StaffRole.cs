using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Users;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Companies;

public class StaffRole : IRowVersionUser
{
    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public CompanyRole Role { get; set; }
    public byte[] RowVersion { get; set; }
    
    public Company Company { get; set; }
    public Staff Staff { get; set; }
}
