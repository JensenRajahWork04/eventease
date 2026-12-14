using EventEase.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        /*
         * This sets up the Code-First database architecture for EventEase. I used this
         * approach so the local database is structured properly and ready to be pushed up to
         * Azure SQL later on.
         *
         * In-text Citation: (Microsoft, 2022)
         *
         * Reference List:
         * Microsoft, 2022. The developer's guide to Azure. Washington: Microsoft Press.
         */

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        // NEW: Registers the EventType lookup table with EF Core.
        // Without this line, EF doesn't know the table should exist.
        public DbSet<EventType> EventTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CRITICAL FIX: Prevent EF Core from cascade-deleting bookings
            // if a venue or event is deleted.
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Venue)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // NEW: Configure the Event → EventType relationship.
            // One EventType can have many Events.
            // SetNull means: if an EventType is deleted, the EventTypeId on Events
            // becomes null rather than deleting the event itself.
            modelBuilder.Entity<Event>()
                .HasOne(e => e.EventType)
                .WithMany(et => et.Events)
                .HasForeignKey(e => e.EventTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── SEED DATA ────────────────────────────────────────────────

            // NEW: Seed the EventType lookup table with sensible defaults.
            // These IDs are hardcoded so the migration is stable and repeatable.
            modelBuilder.Entity<EventType>().HasData(
                new EventType { EventTypeId = 1, Name = "Corporate" },
                new EventType { EventTypeId = 2, Name = "Social" },
                new EventType { EventTypeId = 3, Name = "Sports" },
                new EventType { EventTypeId = 4, Name = "Concert" },
                new EventType { EventTypeId = 5, Name = "Academic" },
                new EventType { EventTypeId = 6, Name = "Private Function" }
            );

            modelBuilder.Entity<Venue>().HasData(
                new Venue
                {
                    VenueId = 1,
                    Name = "Sandton ICC",
                    Location = "Johannesburg, South Africa",
                    Capacity = 2000,
                    Description = "Premier convention center for international exhibitions.",
                    ImageUrl = "https://images.unsplash.com/photo-1519167758481-83f550bb49b3?w=800",
                    IsAvailable = true
                },
                new Venue
                {
                    VenueId = 2,
                    Name = "Durban ICC Centre",
                    Location = "Durban, KwaZulu-Natal",
                    Capacity = 1500,
                    Description = "World-class event space with coastal views.",
                    ImageUrl = "https://images.unsplash.com/photo-1533174072545-7a4b6ad7a6c3?w=800",
                    IsAvailable = true
                }
            );

            // UPDATED: Existing events now have EventTypeId assigned.
            // Business Meeting → Corporate (1), Matric Dance → Social (2)
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    Name = "Business Meeting",
                    Description = "Annual corporate strategy and shareholder meeting.",
                    StartDate = new DateTime(2026, 6, 10, 9, 0, 0),
                    EndDate = new DateTime(2026, 6, 11, 17, 0, 0),
                    EventTypeId = 1  // Corporate
                },
                new Event
                {
                    EventId = 2,
                    Name = "Matric Dance",
                    Description = "End of year high school formal celebration.",
                    StartDate = new DateTime(2026, 11, 20, 18, 0, 0),
                    EndDate = new DateTime(2026, 11, 21, 2, 0, 0),
                    EventTypeId = 2  // Social
                }
            );
        }
    }
}