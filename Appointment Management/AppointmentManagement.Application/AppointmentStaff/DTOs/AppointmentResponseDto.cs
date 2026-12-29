using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AppointmentStaff.DTOs;

public record AppointmentResponseDto
{
    public AppointmentResponseDto(Guid id, string title, string description, string customerName, string companyName,
        string staffName, DateTime start, DateTime end, AppointmentStatus status)
    {
        Id = id;
        Title = title;
        Description = description;
        CustomerName = customerName;
        CompanyName = companyName;
        StaffName = staffName;
        Start = start;
        End = end;
        Status = status;
    }

    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string CustomerName { get; set; }
    public string CompanyName { get; set; }
    public string StaffName { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public AppointmentStatus Status { get; set; }
}
