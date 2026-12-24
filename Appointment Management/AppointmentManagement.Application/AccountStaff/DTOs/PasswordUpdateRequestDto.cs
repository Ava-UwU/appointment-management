using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record PasswordUpdateRequestDto
{
    [Required] public string NewPassword { get; set; }
}
