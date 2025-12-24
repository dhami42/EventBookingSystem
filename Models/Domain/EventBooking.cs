using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Models.Domain
{
	public class EventBooking
	{
		public int Id { get; set; }
		
		[Required]
		public int EventId { get; set; }
		
		[Required]
		[StringLength(100)]
		public string BookerName { get; set; } = string.Empty;
		
		[Required]
		[EmailAddress]
		[StringLength(200)]
		public string BookerEmail { get; set; } = string.Empty;
		
		[StringLength(500)]
		public string? Note { get; set; }
		
		public DateTime BookedAt { get; set; } = DateTime.UtcNow;
		
		[Required]
		[StringLength(20)]
		public string Status { get; set; } = "Confirmed";
		
		// Navigation property
		public virtual Event Event { get; set; } = null!;
	}
}