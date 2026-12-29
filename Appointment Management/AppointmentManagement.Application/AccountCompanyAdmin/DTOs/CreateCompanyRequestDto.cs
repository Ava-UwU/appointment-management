using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountCompanyAdmin.DTOs;

public record CreateCompanyRequestDto
{
    [Required] public string Name { get; set; }
    [Required] public string Description { get; set; }
}
