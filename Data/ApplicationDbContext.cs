using Event_Booking_Application.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Event_Booking_Application.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventChangeHistory> EventChangeHistory { get; set; }
        public DbSet<Event_Booking> Events_Booking {  get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder
                .Entity<Event>()
                .Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            modelBuilder
                .Entity<Event_Booking>()
                .Property(b => b.BookingStatus)
                .HasConversion<string>()
                .HasMaxLength(50);

            modelBuilder
                .Entity<Venue>()
                .Property(a => a.IsVenueAvailable)
                .HasConversion<string>() 
                .HasMaxLength(50);       
        }
    }
}
