using AppointmentManagement.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Settings;

public class StaffCompanySettingsConfig : IEntityTypeConfiguration<StaffCompanySettings>
{
    public void Configure(EntityTypeBuilder<StaffCompanySettings> builder)
    {
        builder.ToTable("staff_company_account_settings_table");
        
        builder.HasKey(x => new
        {
            x.StaffId,
            x.CompanyId
        });

        builder.Property(x => x.ShowEmail)
            .HasDefaultValue(true);

        builder.Property(x => x.ShowPhone)
            .HasDefaultValue(true);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
        
        builder.HasOne(x => x.Staff)
            .WithMany()
            .HasForeignKey(x => x.StaffId)
            .IsRequired();

        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .IsRequired();
    }
}
