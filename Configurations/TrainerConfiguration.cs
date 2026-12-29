using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace G_NET106_MVC_03.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>
    {
        public override void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
        
            builder.Property(t => t.HireDate)
                   .HasDefaultValueSql("GETDATE()");
    
            builder.Property(t => t.Speciality)
                   .IsRequired();
        }
    }
}
