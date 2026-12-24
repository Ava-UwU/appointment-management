using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record RemoveSchRequestDto
{
    [Required] public Guid Id { get; set; }
}
