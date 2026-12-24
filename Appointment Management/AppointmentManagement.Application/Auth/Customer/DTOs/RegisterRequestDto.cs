using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.Auth.Customer.DTOs;

public record RegisterRequestDto
{
    [Required] public string? Name { get; set; }
    [Required] [EmailAddress] public string? Email { get; set; }
    [Phone] public string? Phone { get; set; }
    [Required] public string? Password { get; set; }
}
