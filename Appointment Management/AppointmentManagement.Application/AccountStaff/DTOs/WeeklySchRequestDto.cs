using System.ComponentModel.DataAnnotations;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record WeeklySchRequestDto
{
    [Required] public Guid CompanyId { get; set; }
    [Required] public WeekDay[] WeekDays { get; set; } = [];
    public bool? AllWeek { get; set; }
}
