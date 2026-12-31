using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Entities.Schedules;

namespace AppointmentManagement.Application.AccountStaff.Helpers;

public class TimeSlotMerger
{
    public TimeSlot[]? Merge(TimeOnlyPairDto[] startsEnds, out string? errorMessage)
    {
        if (startsEnds.Length == 0)
        {
            errorMessage = null;
            return Array.Empty<TimeSlot>();
        }

        var startsOrdered = startsEnds.Select(a => a.Start).OrderBy(a => a).ToList();
        var endsOrdered = startsEnds.Select(a => a.End).OrderBy(a => a).ToList();

        var start = 0;
        var count = startsOrdered.Count;
        TimeSlot? lastValid = null;
        while (start < count)
        {
            if (startsOrdered[start] < endsOrdered[start])
            {
                lastValid = new TimeSlot()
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
            return Array.Empty<TimeSlot>();
        }

        var slots = new List<TimeSlot>
        {
            lastValid
        };

        for (int i = start; i < count; i++)
        {
            if (startsOrdered[i] > lastValid.End)
            {
                if (startsOrdered[i] >= endsOrdered[i])
                    continue;

                var slot = new TimeSlot()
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

        var validSlots = new List<TimeSlot>();
        foreach (var slot in slots)
        {
            if (slot.Start > slot.End)
                validSlots.Add(slot);
        }

        errorMessage = null;
        return validSlots.ToArray();
    }
}
