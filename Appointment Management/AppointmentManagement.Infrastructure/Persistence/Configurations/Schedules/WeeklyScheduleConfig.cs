using AppointmentManagement.Domain.Entities.Schedules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Schedules;

public class WeeklyScheduleConfig : IEntityTypeConfiguration<WeeklySchedule>
{
    public void Configure(EntityTypeBuilder<WeeklySchedule> builder)
    {
        builder.ToTable("weekly_schedule_table");
        
        builder.HasKey(x => x.Id);

        builder.Property(x => x.WeekDay)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasMany(x => x.Slots)
            .WithOne()
            .HasForeignKey(x => x.ScheduleId)
            .IsRequired();

        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(y => y.CompanyId)
            .IsRequired();

        builder.HasOne(x => x.Staff)
            .WithMany()
            .HasForeignKey(x => x.StaffId)
            .IsRequired();

        builder.HasIndex(x => x.WeekDay);
    }
}
