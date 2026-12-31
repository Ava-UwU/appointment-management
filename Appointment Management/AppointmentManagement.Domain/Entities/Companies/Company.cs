using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Companies;

public class Company : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public byte[] RowVersion { get; set; }

    public ICollection<StaffRole> Staff { get; set; } = new List<StaffRole>();
}
