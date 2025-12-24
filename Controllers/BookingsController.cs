using EventBookingSystem.Data;
using EventBookingSystem.Models.Domain;
using EventBookingSystem.Models.ViewModels;
using EventBookingSystem.Services.External;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Controllers
{
	[Authorize]
	public class BookingsController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly IMemberbaseService _memberbaseService;
		private readonly ILogger<BookingsController> _logger;

		public BookingsController(
			ApplicationDbContext context, 
			IMemberbaseService memberbaseService,
			ILogger<BookingsController> logger)
		{
			_context = context;
			_memberbaseService = memberbaseService;
			_logger = logger;
		}

		// GET: Bookings/Book/5
		public async Task<IActionResult> Book(int id)
		{
			var eventItem = await _context.Events.FindAsync(id);
			
			if (eventItem == null)
			{
				return NotFound();
			}

			// Check if event is still bookable
			if (eventItem.EventDateTime <= DateTime.Now)
			{
				TempData["Error"] = "This event has already passed and cannot be booked.";
				return RedirectToAction("Details", "Event", new { id });
			}

			if (eventItem.AvailableSpots <= 0)
			{
				TempData["Error"] = "This event is fully booked.";
				return RedirectToAction("Details", "Event", new { id });
			}

			var viewModel = new BookingFormViewModel
			{
				EventId = eventItem.Id,
				EventTitle = eventItem.Title
			};

			return View(viewModel);
		}

		// POST: Bookings/Book
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Book(BookingFormViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var eventItem = await _context.Events
				.Include(e => e.Bookings)
				.FirstOrDefaultAsync(e => e.Id == model.EventId);

			if (eventItem == null)
			{
				ModelState.AddModelError("", "Event not found.");
				return View(model);
			}

			// Check if event is still bookable
			if (eventItem.EventDateTime <= DateTime.Now)
			{
				ModelState.AddModelError("", "This event has already passed and cannot be booked.");
				return View(model);
			}

			if (eventItem.AvailableSpots <= 0)
			{
				ModelState.AddModelError("", "This event is fully booked.");
				return View(model);
			}

			// Check if user already booked this event
			var existingBooking = await _context.EventBookings
				.FirstOrDefaultAsync(eb => eb.EventId == model.EventId && eb.BookerEmail == model.Email);

			if (existingBooking != null)
			{
				ModelState.AddModelError("", "You have already booked this event.");
				return View(model);
			}

			try
			{
				// Create booking in local database
				var booking = new EventBooking
				{
					EventId = model.EventId,
					BookerName = model.Name,
					BookerEmail = model.Email,
					Note = model.Note,
					BookedAt = DateTime.UtcNow,
					Status = "Confirmed"
				};

				_context.EventBookings.Add(booking);
				await _context.SaveChangesAsync();

				_logger.LogInformation("Booking created locally for event {EventId} by {Email}", model.EventId, model.Email);

				// Split name for Memberbase API
				var nameParts = model.Name.Split(' ', 2);
				var firstName = nameParts[0];
				var lastName = nameParts.Length > 1 ? nameParts[1] : "";

				// Create/get contact in Memberbase
				var memberbaseResponse = await _memberbaseService.CreateOrGetContactAsync(firstName, lastName, model.Email);

				var confirmationViewModel = new BookingConfirmationViewModel
				{
					EventTitle = eventItem.Title,
					BookerName = model.Name,
					BookerEmail = model.Email,
					BookedAt = booking.BookedAt,
					BookingId = booking.Id,
					MemberbaseSuccess = memberbaseResponse.Success,
					MemberbaseMessage = memberbaseResponse.Message
				};

				return View("Confirmation", confirmationViewModel);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating booking for event {EventId} by {Email}", model.EventId, model.Email);
				ModelState.AddModelError("", "An error occurred while processing your booking. Please try again.");
				return View(model);
			}
		}

		// GET: Bookings/Confirmation
		public IActionResult Confirmation()
		{
			return View();
		}
	}
}
