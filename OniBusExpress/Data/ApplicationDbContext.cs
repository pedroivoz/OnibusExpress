using Microsoft.EntityFrameworkCore;
using OniBusExpress.Models.Entities;

namespace OniBusExpress.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options){
        }

        public DbSet<Passenger> Passengers { get; set; }

        public DbSet<Way> Ways { get; set; }

        public DbSet<Travel> Travels { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Travel>()
                .HasOne(t => t.Way)
                .WithMany(w => w.Travels)
                .HasForeignKey(t => t.WayId)
                .OnDelete(DeleteBehavior.Restrict);
           
            modelBuilder.Entity<Travel>()
                .Property(t => t.Value)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Ticket>()
                .Property(t => t.Status)
                .HasConversion<int>();

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Travel)
                .WithMany(t => t.Tickets)
                .HasForeignKey(t => t.TravelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Passenger)
                .WithMany(p => p.Tickets)
                .HasForeignKey(t => t.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Passenger>()
                .HasIndex(p => p.Cpf)
                .IsUnique();

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.TicketNumber)
                .IsUnique();
        }
    }
}