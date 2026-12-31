using AppointmentManagement.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Settings;

public class StaffAccountSettingsConfig : IEntityTypeConfiguration<StaffAccountSettings>
{
    public void Configure(EntityTypeBuilder<StaffAccountSettings> builder)
    {
        builder.ToTable("staff_account_settings_table");
        
        builder.HasKey(x => x.StaffId);

        builder.Property(x => x.PassHash)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.VisibleToCustomers)
            .HasDefaultValue(true);

        builder.Property(x => x.VisibleToCompanies)
            .HasDefaultValue(true);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasOne(x => x.Staff)
            .WithOne(x => x.Settings)
            .HasForeignKey<StaffAccountSettings>(x => x.StaffId);
    }
}
