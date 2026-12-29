using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace G_NET106_MVC_03.Configurations
{
    public class MemberConfiguration : GymUserConfiguration<Member>
    {
        public override void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
   
            builder.Property(m => m.JoinDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(m => m.Photo)
                   .HasColumnType("varchar(200)")
                   .HasMaxLength(200)
                   .IsRequired(false);
        }
    }
}
