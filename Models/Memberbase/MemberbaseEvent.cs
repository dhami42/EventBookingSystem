using System.Text.Json.Serialization;

namespace EventBookingSystem.Models.Memberbase
{
	public class MemberbaseEvent
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }
		
		[JsonPropertyName("title")]
		public string Title { get; set; } = string.Empty;
		
		[JsonPropertyName("description")]
		public string Description { get; set; } = string.Empty;
		
		[JsonPropertyName("start_date")]
		public DateTime StartDate { get; set; }
		
		[JsonPropertyName("location")]
		public string Location { get; set; } = string.Empty;
		
		[JsonPropertyName("capacity")]
		public int Capacity { get; set; }
		
		[JsonPropertyName("created_at")]
		public DateTime CreatedAt { get; set; }
		
		[JsonPropertyName("updated_at")]
		public DateTime UpdatedAt { get; set; }
	}
}
