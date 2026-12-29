namespace AppointmentManagement.Application.Common.DTOs;

public record CompanyProfileResponseDto
{
    public CompanyProfileResponseDto(string name, string description, int staffCount)
    {
        Name = name;
        Description = description;
        StaffCount = staffCount;
    }

    public string Name { get; set; }
    public string Description { get; set; }
    public int StaffCount { get; set; }
}
