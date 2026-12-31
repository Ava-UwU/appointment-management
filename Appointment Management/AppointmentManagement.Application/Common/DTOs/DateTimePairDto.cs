namespace AppointmentManagement.Application.Common.DTOs;

public record DateTimePairDto
{
    public DateTimePairDto(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    public DateTime Start { get; init; }
    public DateTime End { get; init; }
}
