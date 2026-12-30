using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record AvailabilityRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public Guid StaffId { get; set; }
    [Required] public DateOnly[] Dates { get; set; } = [];
}
