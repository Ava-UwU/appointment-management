using System.ComponentModel.DataAnnotations;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record WeeklySchRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public DayOfWeek[] WeekDays { get; set; } = [];
    public bool? AllWeek { get; set; }
}
