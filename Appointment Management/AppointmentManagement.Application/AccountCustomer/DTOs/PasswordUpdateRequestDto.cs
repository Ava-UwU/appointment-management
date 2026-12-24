using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountCustomer.DTOs;

public record PasswordUpdateRequestDto
{
    [Required] public string NewPassword { get; set; }
}
