using AppointmentManagement.Domain.Entities.Schedules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Schedules;

public class OverrideScheduleConfig : IEntityTypeConfiguration<OverrideSchedule>
{
    public void Configure(EntityTypeBuilder<OverrideSchedule> builder)
    {
        builder.ToTable("override_schedule_table");
        
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.StaffId)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasMany(x => x.Slots)
            .WithOne()
            .HasForeignKey(x => x.ScheduleId)
            .IsRequired();

        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .IsRequired();

        builder.HasOne(x => x.Staff)
            .WithMany()
            .HasForeignKey(x => x.StaffId)
            .IsRequired();
    }
}
