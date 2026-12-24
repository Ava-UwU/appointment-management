using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Organizations;

public class Organization : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public byte[] RowVersion { get; set; }

    public ICollection<OrganizationStaffRole> Staff { get; set; } = new List<OrganizationStaffRole>();
}
