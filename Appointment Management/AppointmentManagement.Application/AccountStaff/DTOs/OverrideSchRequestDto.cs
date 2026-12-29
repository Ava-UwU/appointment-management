using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record OverrideSchRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public DateOnly[] Dates { get; set; } = [];
}
