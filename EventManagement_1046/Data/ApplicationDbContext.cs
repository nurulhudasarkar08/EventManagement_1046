using System;
using EventManagement_1046.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventManagement_1046.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Use valid C# type names (identifiers cannot start with a digit).
        public DbSet<Event1046> Events_1046 { get; set; }
        public DbSet<Venue1046> Venues_1046 { get; set; }
        public DbSet<Attendee1046> Attendees_1046 { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed Venues
            builder.Entity<Venue1046>().HasData(
                new Venue1046 { Id = 1, Name = "Dhaka Convention", Capacity = 500, HasParking = true, ContactEmail = "contact@dhakaconv.com" },
                new Venue1046 { Id = 2, Name = "Chittagong Hall", Capacity = 300, HasParking = false, ContactEmail = null },
                new Venue1046 { Id = 3, Name = "Sylhet Center", Capacity = 200, HasParking = true, ContactEmail = "info@sylhetcenter.com" },
                new Venue1046 { Id = 4, Name = "Rajshahi Arena", Capacity = 700, HasParking = true, ContactEmail = null },
                new Venue1046 { Id = 5, Name = "Khulna Plaza", Capacity = 150, HasParking = false, ContactEmail = "team@khulnaplaza.com" }
            );

            // Seed Events
            builder.Entity<Event1046>().HasData(
                new Event1046 { Id = 1, Title = "Tech Expo", Date = DateTime.UtcNow.AddDays(7), IsCanceled = false, VenueId = 1, Notes = "Bring ID" },
                new Event1046 { Id = 2, Title = "Startup Meetup", Date = DateTime.UtcNow.AddDays(10), IsCanceled = false, VenueId = 2, Notes = null },
                new Event1046 { Id = 3, Title = "AI Workshop", Date = DateTime.UtcNow.AddDays(15), IsCanceled = false, VenueId = 3, Notes = "Limited seats" },
                new Event1046 { Id = 4, Title = "Career Fair", Date = DateTime.UtcNow.AddDays(20), IsCanceled = false, VenueId = 4, Notes = null },
                new Event1046 { Id = 5, Title = "Community Day", Date = DateTime.UtcNow.AddDays(25), IsCanceled = false, VenueId = 5, Notes = "Family friendly" }
            );

            // Seed Attendees
            builder.Entity<Attendee1046>().HasData(
                new Attendee1046 { Id = 1, FullName = "Ayesha Rahman", Email = "ayesha@example.com", EventId = 1, IsCheckedIn = false },
                new Attendee1046 { Id = 2, FullName = "Kamrul Hasan", Email = null, EventId = 2, IsCheckedIn = false },
                new Attendee1046 { Id = 3, FullName = "Nadia Akter", Email = "nadia@example.com", EventId = 3, IsCheckedIn = true },
                new Attendee1046 { Id = 4, FullName = "Rafiul Islam", Email = "rafiul@example.com", EventId = 4, IsCheckedIn = false },
                new Attendee1046 { Id = 5, FullName = "Shamim Hossain", Email = null, EventId = 5, IsCheckedIn = false }
            );
        }
    }
}
