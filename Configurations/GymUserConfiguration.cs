using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET106_MVC_03.Configurations
{
    public abstract class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            var entityName = typeof(T).Name;

            builder.Property(u => u.Name)
                   .HasColumnType("varchar(50)")
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(u => u.Email)
                   .HasColumnType("varchar(100)")
                   .HasMaxLength(100)
                   .IsRequired();
            builder.HasIndex(u => u.Email)
                   .IsUnique();

            builder.Property(u => u.Phone)
                   .HasColumnType("varchar(11)")
                   .HasMaxLength(11)
                   .IsRequired();
            builder.HasIndex(u => u.Phone)
                   .IsUnique();

            builder.Property(u => u.BuildingNumber)
                   .HasColumnType("varchar(20)")
                   .HasMaxLength(20)
                   .IsRequired();
            builder.Property(u => u.Street)
                   .HasColumnType("varchar(100)")
                   .HasMaxLength(100)
                   .IsRequired();
            builder.Property(u => u.City)
                   .HasColumnType("varchar(50)")
                   .HasMaxLength(50)
                   .IsRequired();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    $"CK_{entityName}_Email",
                    "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint(
                    $"CK_{entityName}_Phone",
                    "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });
        }
    }
}
