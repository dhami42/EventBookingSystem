using EventBookingSystem.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Data
{
	public class ApplicationDbContext : IdentityDbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{
		}
		
		public DbSet<Event> Events { get; set; }
		public DbSet<EventBooking> EventBookings { get; set; }
		
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			
			// Event configuration
			modelBuilder.Entity<Event>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
				entity.Property(e => e.Summary).IsRequired();
				entity.Property(e => e.Location).IsRequired().HasMaxLength(300);
				entity.Property(e => e.Capacity).IsRequired();
				entity.Property(e => e.EventDateTime).IsRequired();
				entity.Property(e => e.CreatedAt).IsRequired();
			});
			
			// EventBooking configuration
			modelBuilder.Entity<EventBooking>(entity =>
			{
				entity.HasKey(eb => eb.Id);
				entity.Property(eb => eb.BookerName).IsRequired().HasMaxLength(100);
				entity.Property(eb => eb.BookerEmail).IsRequired().HasMaxLength(200);
				entity.Property(eb => eb.Note).HasMaxLength(500);
				entity.Property(eb => eb.Status).IsRequired().HasMaxLength(20);
				entity.Property(eb => eb.BookedAt).IsRequired();
				
				// Foreign key relationship
				entity.HasOne(eb => eb.Event)
					.WithMany(e => e.Bookings)
					.HasForeignKey(eb => eb.EventId)
					.OnDelete(DeleteBehavior.Cascade);
			});
		}
	}
}