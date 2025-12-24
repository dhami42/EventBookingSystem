using EventBookingSystem.Data;
using EventBookingSystem.Models.Domain;
using EventBookingSystem.Services.External;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Controllers.Api
{
	[ApiController]
	[Route("api/[controller]")]
	public class MemberbaseSyncController : ControllerBase
	{
		private readonly ApplicationDbContext _context;
		private readonly IMemberbaseService _memberbaseService;
		private readonly ILogger<MemberbaseSyncController> _logger;

		public MemberbaseSyncController(
			ApplicationDbContext context,
			IMemberbaseService memberbaseService,
			ILogger<MemberbaseSyncController> logger)
		{
			_context = context;
			_memberbaseService = memberbaseService;
			_logger = logger;
		}

		/// <summary>
		/// Syncs events from Memberbase API to local database
		/// </summary>
		/// <returns>Sync result with count of new events added</returns>
		[HttpPost("sync-events")]
		public async Task<IActionResult> SyncEvents()
		{
			try
			{
				_logger.LogInformation("Starting event sync from Memberbase");

				// Get events from Memberbase
				var memberbaseEvents = await _memberbaseService.GetEventsAsync();

				if (!memberbaseEvents.Any())
				{
					_logger.LogInformation("No events found in Memberbase");
					return Ok(new { message = "No events found in Memberbase", newEventsAdded = 0 });
				}

				// Get existing event titles to avoid duplicates
				var existingEventTitles = await _context.Events
					.Select(e => e.Title.ToLower())
					.ToListAsync();

				var newEvents = new List<Event>();

				foreach (var memberbaseEvent in memberbaseEvents)
				{
					// Check if event already exists (by title)
					if (!existingEventTitles.Contains(memberbaseEvent.Title.ToLower()))
					{
						var newEvent = new Event
						{
							Title = memberbaseEvent.Title,
							Summary = $"<p>{memberbaseEvent.Description}</p>",
							EventDateTime = memberbaseEvent.StartDate,
							Location = memberbaseEvent.Location,
							Capacity = memberbaseEvent.Capacity,
							CreatedAt = DateTime.UtcNow
						};

						newEvents.Add(newEvent);
						_logger.LogInformation("Adding new event from Memberbase: {Title}", memberbaseEvent.Title);
					}
					else
					{
						_logger.LogInformation("Event already exists, skipping: {Title}", memberbaseEvent.Title);
					}
				}

				if (newEvents.Any())
				{
					_context.Events.AddRange(newEvents);
					await _context.SaveChangesAsync();
					_logger.LogInformation("Successfully added {Count} new events from Memberbase", newEvents.Count);
				}

				return Ok(new 
				{ 
					message = $"Event sync completed successfully", 
					newEventsAdded = newEvents.Count,
					totalMemberbaseEvents = memberbaseEvents.Count(),
					existingEvents = memberbaseEvents.Count() - newEvents.Count
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred during event sync from Memberbase");
				return StatusCode(500, new { message = "An error occurred during sync", error = ex.Message });
			}
		}

		/// <summary>
		/// Gets sync status and statistics
		/// </summary>
		/// <returns>Sync statistics</returns>
		[HttpGet("sync-status")]
		public async Task<IActionResult> GetSyncStatus()
		{
			try
			{
				var totalLocalEvents = await _context.Events.CountAsync();
				var upcomingEvents = await _context.Events
					.Where(e => e.EventDateTime > DateTime.Now)
					.CountAsync();
				var totalBookings = await _context.EventBookings.CountAsync();

				return Ok(new
				{
					totalLocalEvents,
					upcomingEvents,
					totalBookings,
					lastSyncTime = DateTime.UtcNow // This could be stored in database for real tracking
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting sync status");
				return StatusCode(500, new { message = "Error getting sync status", error = ex.Message });
			}
		}
	}
}