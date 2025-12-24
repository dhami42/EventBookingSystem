using EventBookingSystem.Models.Domain;

namespace EventBookingSystem.Models.ViewModels
{
	public class EventDetailViewModel
	{
		public Event Event { get; set; } = null!;
		public bool CanBook { get; set; }
		public bool IsUserAuthenticated { get; set; }
		public int BookingsCount { get; set; }
		public int AvailableSpots { get; set; }
	}
}
