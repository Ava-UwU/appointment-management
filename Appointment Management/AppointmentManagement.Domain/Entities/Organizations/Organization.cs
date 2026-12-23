namespace AppointmentManagement.Domain.Entities.Organizations;

public class Organization
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public ICollection<OrganizationStaffRole> Staff { get; set; } = new List<OrganizationStaffRole>();
}
