using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountCustomer.DTOs;

public record CustomerPassUpdateRequestDto
{
    [Required] public string NewPassword { get; set; }
}
