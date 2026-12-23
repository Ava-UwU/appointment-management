using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;

public record OrgStaffLoginRequestDto
{
    [Required] [EmailAddress] public string? Email { get; set; }
    [Required] public string? Password { get; set; }
}
