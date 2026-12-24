using System.ComponentModel.DataAnnotations;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record SetOverrideSchRequestDto
{
    public Guid? Id { get; set; }
    [Required] public Guid CompanyId { get; set; }
    public bool? OffDay { get; set; }
    [Required] public DateOnly Date { get; set; }
    [Required] public TimeOnly Start { get; set; }
    [Required] public TimeOnly End { get; set; }
}
