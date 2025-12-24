using EventBookingSystem.Data;
using EventBookingSystem.Models.Domain;
using EventBookingSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EventBookingSystem.Controllers
{
	[Authorize(Roles = "Admin")]
	public class AdminController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly ILogger<AdminController> _logger;

		public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
		{
			_context = context;
			_logger = logger;
		}

		// GET: Admin
		public async Task<IActionResult> Index()
		{
			var events = await _context.Events
				.Include(e => e.Bookings)
				.OrderByDescending(e => e.CreatedAt)
				.ToListAsync();

			var viewModel = new AdminDashboardViewModel
			{
				Events = events,
				TotalEvents = events.Count,
				TotalBookings = events.Sum(e => e.Bookings.Count),
				UpcomingEvents = events.Count(e => e.EventDateTime > DateTime.Now)
			};

			return View(viewModel);
		}

		// GET: Admin/CreateEvent
		public IActionResult CreateEvent()
		{
			return View();
		}

		// POST: Admin/CreateEvent
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateEvent(CreateEventViewModel model)
		{
			if (ModelState.IsValid)
			{
				var eventItem = new Event
				{
					Title = model.Title,
					Summary = model.Summary,
					EventDateTime = model.EventDateTime,
					Location = model.Location,
					Capacity = model.Capacity,
					CreatedAt = DateTime.UtcNow
				};

				_context.Events.Add(eventItem);
				await _context.SaveChangesAsync();

				TempData["Success"] = "Event created successfully!";
				return RedirectToAction(nameof(Index));
			}

			return View(model);
		}

		// GET: Admin/EditEvent/5
		public async Task<IActionResult> EditEvent(int id)
		{
			var eventItem = await _context.Events.FindAsync(id);
			if (eventItem == null)
			{
				return NotFound();
			}

			var viewModel = new EditEventViewModel
			{
				Id = eventItem.Id,
				Title = eventItem.Title,
				Summary = eventItem.Summary,
				EventDateTime = eventItem.EventDateTime,
				Location = eventItem.Location,
				Capacity = eventItem.Capacity
			};

			return View(viewModel);
		}

		// POST: Admin/EditEvent/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditEvent(int id, EditEventViewModel model)
		{
			if (id != model.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				var eventItem = await _context.Events.FindAsync(id);
				if (eventItem == null)
				{
					return NotFound();
				}

				eventItem.Title = model.Title;
				eventItem.Summary = model.Summary;
				eventItem.EventDateTime = model.EventDateTime;
				eventItem.Location = model.Location;
				eventItem.Capacity = model.Capacity;

				await _context.SaveChangesAsync();

				TempData["Success"] = "Event updated successfully!";
				return RedirectToAction(nameof(Index));
			}

			return View(model);
		}

		// GET: Admin/EventBookings/5
		public async Task<IActionResult> EventBookings(int id)
		{
			var eventItem = await _context.Events
				.Include(e => e.Bookings)
				.FirstOrDefaultAsync(e => e.Id == id);

			if (eventItem == null)
			{
				return NotFound();
			}

			return View(eventItem);
		}

		// POST: Admin/DeleteEvent/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteEvent(int id)
		{
			var eventItem = await _context.Events.FindAsync(id);
			if (eventItem != null)
			{
				_context.Events.Remove(eventItem);
				await _context.SaveChangesAsync();
				TempData["Success"] = "Event deleted successfully!";
			}

			return RedirectToAction(nameof(Index));
		}
	}

	// ViewModels for Admin
	public class AdminDashboardViewModel
	{
		public IEnumerable<Event> Events { get; set; } = new List<Event>();
		public int TotalEvents { get; set; }
		public int TotalBookings { get; set; }
		public int UpcomingEvents { get; set; }
	}

	public class CreateEventViewModel
	{
		[Required]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required]
		public string Summary { get; set; } = string.Empty;

		[Required]
		public DateTime EventDateTime { get; set; } = DateTime.Now.AddDays(7);

		[Required]
		[StringLength(300)]
		public string Location { get; set; } = string.Empty;

		[Required]
		[Range(1, 1000)]
		public int Capacity { get; set; } = 50;
	}

	public class EditEventViewModel : CreateEventViewModel
	{
		public int Id { get; set; }
	}
}