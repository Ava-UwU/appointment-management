using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Organizations;

public class OrganizationStaffRole
{
    public Guid OrganizationId { get; set; }
    public Guid OrganizationStaffId { get; set; }
    public OrganizationRole Role { get; set; }
    
    public Organization Organization { get; set; }
}
