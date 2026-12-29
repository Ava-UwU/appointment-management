using AppointmentManagement.Domain.Entities.Company;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository.Aggregates;

public class StaffRoleAgg
{
    public StaffRoleAgg(Staff staff, StaffRole role)
    {
        Staff = staff;
        Role = role;
    }

    public Staff Staff { get; set; }
    public StaffRole Role { get; set; }
}
