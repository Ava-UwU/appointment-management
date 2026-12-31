using AppointmentManagement.Domain.Entities.Common;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Entities.Users;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Appointments;

public class Appointment : IRowVersionUser
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Guid CustomerId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public AppointmentStatus Status { get; set; }
    public byte[] RowVersion { get; set; }

    public Customer Customer { get; set; }
    public Company Company { get; set; }
    public Staff Staff { get; set; }
}
