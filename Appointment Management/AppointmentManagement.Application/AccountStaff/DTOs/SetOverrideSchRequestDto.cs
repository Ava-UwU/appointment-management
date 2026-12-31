using System.ComponentModel.DataAnnotations;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record SetOverrideSchRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public DateOnly Date { get; set; }
    public bool? OffDay { get; set; }
    public TimeOnlyPairDto[]? StartEnds { get; set; } = [];
}
