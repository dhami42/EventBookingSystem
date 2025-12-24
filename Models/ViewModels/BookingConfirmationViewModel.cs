namespace EventBookingSystem.Models.ViewModels
{
	public class BookingConfirmationViewModel
	{
		public string EventTitle { get; set; } = string.Empty;
		public string BookerName { get; set; } = string.Empty;
		public string BookerEmail { get; set; } = string.Empty;
		public DateTime BookedAt { get; set; }
		public bool MemberbaseSuccess { get; set; }
		public string? MemberbaseMessage { get; set; }
		public int BookingId { get; set; }
	}
}
