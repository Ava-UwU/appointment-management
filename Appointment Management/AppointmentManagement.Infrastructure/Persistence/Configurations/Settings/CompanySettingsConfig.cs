using AppointmentManagement.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Settings;

public class CompanySettingsConfig : IEntityTypeConfiguration<CompanySettings>
{
    public void Configure(EntityTypeBuilder<CompanySettings> builder)
    {
        builder.ToTable("company_settings_table");
        
        builder.HasKey(x => x.CompanyId);

        builder.Property(x => x.VisibleToCustomers)
            .HasDefaultValue(true);
        
        builder.HasOne(x => x.Company)
            .WithOne(x => x.Settings)
            .HasForeignKey<CompanySettings>(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}
