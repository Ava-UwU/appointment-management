using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AppointmentCustomer.DTOs;

public record AppointmentRequestDto
{
    [Required] public string Title { get; set; }
    public string Description { get; set; }
    [Required] public Guid CompanyId { get; set; }
    [Required] public Guid StaffId { get; set; }
    [Required] public DateTime Start { get; set; }
}
