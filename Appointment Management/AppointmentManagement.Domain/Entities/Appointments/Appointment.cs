using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Domain.Entities.Appointments;

public class Appointment
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Guid CustomerId { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid OrganizationStaffId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public AppointmentStatus Status { get; set; }
}
