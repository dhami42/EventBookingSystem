using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Models.Domain
{
	public class Event
	{
		public int Id { get; set; }
		
		[Required]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;
		
		[Required]
		public string Summary { get; set; } = string.Empty;
		
		[Required]
		public DateTime EventDateTime { get; set; }
		
		[Required]
		[StringLength(300)]
		public string Location { get; set; } = string.Empty;
		
		[Required]
		[Range(1, int.MaxValue)]
		public int Capacity { get; set; }
		
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		
		// Navigation property
		public virtual ICollection<EventBooking> Bookings { get; set; } = new List<EventBooking>();
		
		// Computed property for available spots
		public int AvailableSpots => Capacity - Bookings.Count;
	}
}