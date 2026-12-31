using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Entities.Schedules;

namespace AppointmentManagement.Application.AccountStaff.Helpers;

public class TimeSlotMerger
{
    public Timeslot[]? Merge(TimeOnlyPairDto[] startsEnds, Guid scheduleId, out string? errorMessage)
    {
        if (startsEnds.Length == 0)
        {
            errorMessage = null;
            return Array.Empty<Timeslot>();
        }

        var startsOrdered = startsEnds.Select(a => a.Start).OrderBy(a => a).ToList();
        var endsOrdered = startsEnds.Select(a => a.End).OrderBy(a => a).ToList();

        var start = 0;
        var count = startsOrdered.Count;
        Timeslot? lastValid = null;
        while (start < count)
        {
            if (startsOrdered[start] < endsOrdered[start])
            {
                lastValid = new Timeslot(scheduleId)
                {
                    Start = startsOrdered[start],
                    End = endsOrdered[start]
                };

                start++;
                break;
            }

            start++;
        }

        if (lastValid == null)
        {
            var startsString = string.Join(", ", startsOrdered);
            var endsString = string.Join(", ", endsOrdered);
            errorMessage = "Timeslot data is possibly corrupt" +
                           $"{Environment.NewLine}" +
                           $"{startsString}" +
                           $"{Environment.NewLine}" +
                           $"{endsString}";
            return Array.Empty<Timeslot>();
        }

        var slots = new List<Timeslot>
        {
            lastValid
        };

        for (int i = start; i < count; i++)
        {
            if (startsOrdered[i] > lastValid.End)
            {
                if (startsOrdered[i] >= endsOrdered[i])
                    continue;

                var slot = new Timeslot(scheduleId)
                {
                    Start = startsOrdered[i],
                    End = endsOrdered[i]
                };
                slots.Add(slot);
                lastValid = slot;
            }

            else
                lastValid.End = endsOrdered[i];
        }

        var validSlots = new List<Timeslot>();
        foreach (var slot in slots)
        {
            if (slot.Start > slot.End)
                validSlots.Add(slot);
        }

        errorMessage = null;
        return validSlots.ToArray();
    }
}
