using EventBookingSystem.Configuration;
using EventBookingSystem.Models.Memberbase;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace EventBookingSystem.Services.External
{
	public interface IMemberbaseService
	{
		Task<MemberbaseContactResponse> CreateOrGetContactAsync(string firstName, string lastName, string email);
		Task<IEnumerable<MemberbaseEvent>> GetEventsAsync();
	}

	public class MemberbaseService : IMemberbaseService
	{
		private readonly HttpClient _httpClient;
		private readonly MemberbaseSettings _settings;
		private readonly ILogger<MemberbaseService> _logger;

		public MemberbaseService(HttpClient httpClient, IOptions<MemberbaseSettings> settings, ILogger<MemberbaseService> logger)
		{
			_httpClient = httpClient;
			_settings = settings.Value;
			_logger = logger;

			_httpClient.BaseAddress = new Uri(_settings.BaseUrl);
			_httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_settings.ApiKey}");
			_httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
			_httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
		}

		public async Task<MemberbaseContactResponse> CreateOrGetContactAsync(string firstName, string lastName, string email)
		{
			try
			{
				var request = new MemberbaseContactRequest
				{
					FirstName = firstName,
					LastName = lastName,
					Email = email
				};

				var json = JsonSerializer.Serialize(request);
				var content = new StringContent(json, Encoding.UTF8, "application/json");

				_logger.LogInformation("Creating/getting contact in Memberbase for email: {Email}", email);

				var response = await _httpClient.PostAsync("/contacts", content);
				var responseContent = await response.Content.ReadAsStringAsync();

				if (response.IsSuccessStatusCode)
				{
					var result = JsonSerializer.Deserialize<MemberbaseContactResponse>(responseContent);
					_logger.LogInformation("Successfully processed contact in Memberbase: {Email}", email);
					return result ?? new MemberbaseContactResponse { Success = false, Message = "Invalid response format" };
				}
				else
				{
					_logger.LogError("Failed to create/get contact in Memberbase. Status: {StatusCode}, Response: {Response}", 
						response.StatusCode, responseContent);
					return new MemberbaseContactResponse 
					{ 
						Success = false, 
						Message = $"API Error: {response.StatusCode}" 
					};
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Exception occurred while creating/getting contact in Memberbase for email: {Email}", email);
				return new MemberbaseContactResponse 
				{ 
					Success = false, 
					Message = "Service unavailable. Please try again later." 
				};
			}
		}

		public async Task<IEnumerable<MemberbaseEvent>> GetEventsAsync()
		{
			try
			{
				_logger.LogInformation("Fetching events from Memberbase");

				var response = await _httpClient.GetAsync("/events");
				var responseContent = await response.Content.ReadAsStringAsync();

				if (response.IsSuccessStatusCode)
				{
					var events = JsonSerializer.Deserialize<IEnumerable<MemberbaseEvent>>(responseContent);
					_logger.LogInformation("Successfully fetched {Count} events from Memberbase", events?.Count() ?? 0);
					return events ?? new List<MemberbaseEvent>();
				}
				else
				{
					_logger.LogError("Failed to fetch events from Memberbase. Status: {StatusCode}, Response: {Response}", 
						response.StatusCode, responseContent);
					return new List<MemberbaseEvent>();
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Exception occurred while fetching events from Memberbase");
				return new List<MemberbaseEvent>();
			}
		}
	}
}