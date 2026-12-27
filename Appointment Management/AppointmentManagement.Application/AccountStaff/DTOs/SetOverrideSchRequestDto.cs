using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record SetOverrideSchRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public DateOnly Date { get; set; }
    public bool? OffDay { get; set; }
    public TimeOnly[]? Start { get; set; } = [];
    public TimeOnly[]? End { get; set; } = [];
}
