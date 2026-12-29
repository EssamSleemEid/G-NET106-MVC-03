using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace G_NET106_MVC_03
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<Trainer> Trainers { get; set; } = null!;
        public DbSet<Plan> Plans { get; set; } = null!;
        public DbSet<Session> Sessions { get; set; } = null!;
        public DbSet<Membership> Memberships { get; set; } = null!;
    }
}
