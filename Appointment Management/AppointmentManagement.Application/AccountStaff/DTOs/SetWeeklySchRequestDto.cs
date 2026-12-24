using System.ComponentModel.DataAnnotations;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record SetWeeklySchRequestDto
{
    public Guid? Id { get; set; }
    [Required] public Guid CompanyId { get; set; }
    [Required] public WeekDay WeekDay { get; set; }
    [Required] public TimeOnly Start { get; set; }
    [Required] public TimeOnly End { get; set; }
}
