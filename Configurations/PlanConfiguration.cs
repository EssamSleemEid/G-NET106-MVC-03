using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET106_MVC_03.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name)
                   .HasColumnType("varchar(50)")
                   .HasMaxLength(50)
                   .IsRequired();
            builder.Property(p => p.Description)
                   .HasColumnType("varchar(500)")
                   .HasMaxLength(500)
                   .IsRequired();
            builder.Property(p => p.Price)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();
            builder.Property(p => p.IsActive)
                   .HasDefaultValue(true);
      
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Plan_DurationDays",
                    "[DurationDays] BETWEEN 1 AND 365");
            });
        }
    }
}
