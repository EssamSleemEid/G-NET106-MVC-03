using G_NET106_MVC_03.Models;
using Microsoft.EntityFrameworkCore;

namespace G_NET106_MVC_03
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<Trainer> Trainers { get; set; } = null!;
        public DbSet<Plan> Plans { get; set; } = null!;
        public DbSet<Session> Sessions { get; set; } = null!;
        public DbSet<Membership> Memberships { get; set; } = null!;
    }
}
