using System.Text.Json.Serialization;

namespace EventBookingSystem.Models.Memberbase
{
	public class MemberbaseContactResponse
	{
		[JsonPropertyName("data")]
		public MemberbaseContact? Data { get; set; }
		
		[JsonPropertyName("message")]
		public string Message { get; set; } = string.Empty;
		
		[JsonPropertyName("success")]
		public bool Success { get; set; }
	}
}
