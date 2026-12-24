using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.Auth.Staff.DTOs;

public record LoginRequestDto
{
    [Required] [EmailAddress] public string? Email { get; set; }
    [Required] public string? Password { get; set; }
}
