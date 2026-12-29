using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET106_MVC_03.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.Description)
                   .HasColumnType("varchar(500)")
                   .HasMaxLength(500)
                   .IsRequired();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Session_Capacity",
                    "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint(
                    "CK_Session_EndDate",
                    "[EndDate] > [StartDate]");
            });
  
            builder.HasOne(s => s.Trainer)
                   .WithMany(tr => tr.Sessions)
                   .HasForeignKey(s => s.TrainerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
