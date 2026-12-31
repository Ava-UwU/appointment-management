using AppointmentManagement.Domain.Entities.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Settings;

public class CustomerAccountSettingsConfig : IEntityTypeConfiguration<CustomerAccountSettings>
{
    public void Configure(EntityTypeBuilder<CustomerAccountSettings> builder)
    {
        builder.ToTable("customers_account_settings_table");
        
        builder.HasKey(x => x.CustomerId);

        builder.Property(x => x.PassHash)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
        
        builder.HasOne(x => x.Customer)
            .WithOne(x => x.Settings)
            .HasForeignKey<CustomerAccountSettings>(x => x.CustomerId)
            .IsRequired();
    }
}
