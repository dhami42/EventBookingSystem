using EventBookingSystem.Models.Domain;

namespace EventBookingSystem.Models.ViewModels
{
	public class EventListViewModel
	{
		public IEnumerable<Event> Events { get; set; } = new List<Event>();
		public DateTime? SearchDate { get; set; }
		public string SearchTerm { get; set; } = string.Empty;
		public int TotalEvents { get; set; }
	}
}
