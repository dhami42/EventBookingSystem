using System.Text.Json.Serialization;

namespace EventBookingSystem.Models.Memberbase
{
	public class MemberbaseContactRequest
	{
		[JsonPropertyName("first_name")]
		public string FirstName { get; set; } = string.Empty;
		
		[JsonPropertyName("last_name")]
		public string LastName { get; set; } = string.Empty;
		
		[JsonPropertyName("email")]
		public string Email { get; set; } = string.Empty;
	}
}
