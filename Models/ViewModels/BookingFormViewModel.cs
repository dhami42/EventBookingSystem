using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Models.ViewModels
{
	public class BookingFormViewModel
	{
		public int EventId { get; set; }
		public string EventTitle { get; set; } = string.Empty;
		
		[Required(ErrorMessage = "Name is required")]
		[StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
		public string Name { get; set; } = string.Empty;
		
		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Please enter a valid email address")]
		[StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
		public string Email { get; set; } = string.Empty;
		
		[StringLength(500, ErrorMessage = "Note cannot exceed 500 characters")]
		public string? Note { get; set; }
	}
}
