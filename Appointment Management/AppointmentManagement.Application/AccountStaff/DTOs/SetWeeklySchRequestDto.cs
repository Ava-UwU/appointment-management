using System.ComponentModel.DataAnnotations;
using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record SetWeeklySchRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public DayOfWeek WeekDay { get; set; }
    [Required] public TimeOnlyPairDto[] StartEnds { get; set; } = [];
}
