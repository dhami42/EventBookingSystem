using System.Text.Json.Serialization;

namespace EventBookingSystem.Models.Memberbase
{
	public class MemberbaseContact
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }
		
		[JsonPropertyName("first_name")]
		public string FirstName { get; set; } = string.Empty;
		
		[JsonPropertyName("last_name")]
		public string LastName { get; set; } = string.Empty;
		
		[JsonPropertyName("email")]
		public string Email { get; set; } = string.Empty;
		
		[JsonPropertyName("created_at")]
		public DateTime CreatedAt { get; set; }
		
		[JsonPropertyName("updated_at")]
		public DateTime UpdatedAt { get; set; }
	}
}
