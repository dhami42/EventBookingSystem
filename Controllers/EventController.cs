using EventBookingSystem.Data;
using EventBookingSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Controllers
{
	public class EventController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly ILogger<EventController> _logger;

		public EventController(ApplicationDbContext context, ILogger<EventController> logger)
		{
			_context = context;
			_logger = logger;
		}

		// GET: Event
		public async Task<IActionResult> Index(DateTime? searchDate, string searchTerm = "")
		{
			var query = _context.Events.AsQueryable();

			// Filter by date if provided
			if (searchDate.HasValue)
			{
				var searchDateOnly = searchDate.Value.Date;
				query = query.Where(e => e.EventDateTime.Date == searchDateOnly);
			}

			// Filter by search term if provided
			if (!string.IsNullOrWhiteSpace(searchTerm))
			{
				query = query.Where(e => e.Title.Contains(searchTerm) || e.Location.Contains(searchTerm));
			}

			// Only show future events
			query = query.Where(e => e.EventDateTime > DateTime.Now);

			// Order by event date
			query = query.OrderBy(e => e.EventDateTime);

			var events = await query.Include(e => e.Bookings).ToListAsync();

			var viewModel = new EventListViewModel
			{
				Events = events,
				SearchDate = searchDate,
				SearchTerm = searchTerm,
				TotalEvents = events.Count()
			};

			return View(viewModel);
		}

		// GET: Event/Details/5
		public async Task<IActionResult> Details(int id)
		{
			var eventItem = await _context.Events
				.Include(e => e.Bookings)
				.FirstOrDefaultAsync(e => e.Id == id);

			if (eventItem == null)
			{
				return NotFound();
			}

			var viewModel = new EventDetailViewModel
			{
				Event = eventItem,
				CanBook = eventItem.EventDateTime > DateTime.Now && eventItem.AvailableSpots > 0,
				IsUserAuthenticated = User.Identity?.IsAuthenticated ?? false,
				BookingsCount = eventItem.Bookings.Count,
				AvailableSpots = eventItem.AvailableSpots
			};

			return View(viewModel);
		}

		// GET: Event/TestMemberbase (for testing API integration)
		public IActionResult TestMemberbase()
		{
			return View();
		}
	}
}
