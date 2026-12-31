using AppointmentManagement.Domain.Entities.Schedules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Schedules;

public class TimeslotConfig : IEntityTypeConfiguration<Timeslot>
{
    public void Configure(EntityTypeBuilder<Timeslot> builder)
    {
        builder.ToTable("timeslots_table");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.ScheduleId)
            .IsRequired();
        
        builder.Property(x => x.Start)
            .IsRequired();

        builder.Property(x => x.End)
            .IsRequired();

        builder.HasIndex(x => x.ScheduleId);
    }
}
