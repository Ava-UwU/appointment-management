using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Organizations;

public class OrganizationStaffRole : IRowVersionUser
{
    public Guid OrganizationId { get; set; }
    public Guid OrganizationStaffId { get; set; }
    public OrganizationRole Role { get; set; }
    public byte[] RowVersion { get; set; }
    
    public Organization Organization { get; set; }
}
