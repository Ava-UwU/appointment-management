using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Common.DTOs;

public record AppointmentResponseDto
{
    public AppointmentResponseDto(Guid id, string title, string description, string customerName, string companyName,
        string staffName, DateTimePairDto startEnds, AppointmentStatus status)
    {
        Id = id;
        Title = title;
        Description = description;
        CustomerName = customerName;
        CompanyName = companyName;
        StaffName = staffName;
        StartEnds = startEnds;
        Status = status;
    }

    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string CustomerName { get; set; }
    public string CompanyName { get; set; }
    public string StaffName { get; set; }
    public DateTimePairDto StartEnds { get; set; }
    public AppointmentStatus Status { get; set; }
}
