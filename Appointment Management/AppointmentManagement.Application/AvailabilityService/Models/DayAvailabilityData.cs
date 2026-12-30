namespace AppointmentManagement.Application.AvailabilityService.Models;

public record DayAvailabilityData
{
    public DayAvailabilityData(Guid companyId, Guid staffId, bool offDay, DateTime[] start, DateTime[] end)
    {
        CompanyId = companyId;
        StaffId = staffId;
        OffDay = offDay;
        Start = start;
        End = end;
    }

    public DayAvailabilityData(DateTime[] start, DateTime[] end)
    {
        Start = start;
        End = end;
    }

    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public bool OffDay { get; set; }
    public DateTime[] Start { get; set; } = [];
    public DateTime[] End { get; set; } = [];
}
