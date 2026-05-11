using Microsoft.EntityFrameworkCore;
using UserRegistrationSystem.WebApi.Models;

namespace UserRegistrationSystem.WebApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<User> Users { get; set; }

        public DbSet<Address> Addresses { get; set; }

        public DbSet<House> Houses { get; set; }

        public DbSet<Car> Cars { get; set; }

        public DbSet<FamilyMember> FamilyMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Address)
                .WithOne(a => a.User)
                .HasForeignKey<Address>(a => a.UserId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.House)
                .WithOne(h => h.User)
                .HasForeignKey<House>(h => h.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Cars)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.FamilyMembers)
                .WithOne(f => f.User)
                .HasForeignKey(f => f.UserId);
        }
    }
}
