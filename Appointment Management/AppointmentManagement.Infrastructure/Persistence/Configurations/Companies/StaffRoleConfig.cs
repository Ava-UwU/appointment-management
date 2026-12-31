using AppointmentManagement.Domain.Entities.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastructure.Persistence.Configurations.Companies;

public class StaffRoleConfig : IEntityTypeConfiguration<StaffRole>
{
    public void Configure(EntityTypeBuilder<StaffRole> builder)
    {
        builder.ToTable("staff_roles_table");
        
        builder.HasKey(x => new
        {
            x.CompanyId,
            x.StaffId
        });

        builder.Property(x => x.Role)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasOne(x => x.Company)
            .WithMany(x => x.Staff)
            .HasForeignKey(x => x.CompanyId)
            .IsRequired();

        builder.HasOne(x => x.Staff)
            .WithMany()
            .HasForeignKey(x => x.StaffId)
            .IsRequired();

        builder.HasIndex(x => x.Role);
    }
}
