namespace AppointmentManagement.Application.Common.DTOs;

public record TimeOnlyPairDto
{
    public TimeOnlyPairDto(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    public TimeOnly Start { get; init; }
    public TimeOnly End { get; init; }
}
