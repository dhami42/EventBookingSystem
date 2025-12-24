using EventBookingSystem.Models.Domain;

namespace EventBookingSystem.Data.Seed
{
	public static class DataSeeder
	{
		public static async Task SeedAsync(ApplicationDbContext context)
		{
			// Check if we already have events
			if (context.Events.Any())
			{
				return; // Database has been seeded
			}

			var events = new List<Event>
			{
				new Event
				{
					Title = "Annual Tech Conference 2025",
					Summary = "<p>Join us for our annual technology conference featuring the latest innovations in software development, AI, and digital transformation.</p><p>This year's conference will include keynote speakers from leading tech companies, hands-on workshops, and networking opportunities.</p>",
					EventDateTime = DateTime.Now.AddDays(30),
					Location = "Convention Center, Downtown",
					Capacity = 200,
					CreatedAt = DateTime.UtcNow
				},
				new Event
				{
					Title = "Community Networking Mixer",
					Summary = "<p>Connect with fellow professionals in a relaxed, informal setting. Perfect for making new connections and strengthening existing relationships.</p><p>Light refreshments will be provided.</p>",
					EventDateTime = DateTime.Now.AddDays(15),
					Location = "Rooftop Lounge, City Center",
					Capacity = 50,
					CreatedAt = DateTime.UtcNow
				},
				new Event
				{
					Title = "Workshop: Digital Marketing Strategies",
					Summary = "<p>Learn the latest digital marketing techniques and strategies to grow your business online.</p><p>Topics covered include SEO, social media marketing, content creation, and analytics.</p>",
					EventDateTime = DateTime.Now.AddDays(7),
					Location = "Training Room A, Business Hub",
					Capacity = 30,
					CreatedAt = DateTime.UtcNow
				},
				new Event
				{
					Title = "Charity Fundraising Gala",
					Summary = "<p>An elegant evening supporting local charities. Join us for dinner, entertainment, and the opportunity to make a difference in our community.</p><p>Formal attire requested.</p>",
					EventDateTime = DateTime.Now.AddDays(45),
					Location = "Grand Ballroom, Luxury Hotel",
					Capacity = 150,
					CreatedAt = DateTime.UtcNow
				},
				new Event
				{
					Title = "Startup Pitch Competition",
					Summary = "<p>Watch innovative startups pitch their ideas to a panel of investors and industry experts.</p><p>Great opportunity to see emerging technologies and business models.</p>",
					EventDateTime = DateTime.Now.AddDays(21),
					Location = "Innovation Center Auditorium",
					Capacity = 100,
					CreatedAt = DateTime.UtcNow
				}
			};

			context.Events.AddRange(events);
			await context.SaveChangesAsync();
		}
	}
}