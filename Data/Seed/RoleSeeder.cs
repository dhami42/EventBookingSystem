using Microsoft.AspNetCore.Identity;

namespace EventBookingSystem.Data.Seed
{
	public static class RoleSeeder
	{
		public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
		{
			// Create roles if they don't exist
			string[] roleNames = { "Admin", "User" };
			
			foreach (var roleName in roleNames)
			{
				if (!await roleManager.RoleExistsAsync(roleName))
				{
					await roleManager.CreateAsync(new IdentityRole(roleName));
				}
			}

			// Create default admin user
			var adminEmail = "admin@eventbooking.com";
			var adminUser = await userManager.FindByEmailAsync(adminEmail);
			
			if (adminUser == null)
			{
				adminUser = new IdentityUser
				{
					UserName = adminEmail,
					Email = adminEmail,
					EmailConfirmed = true
				};
				
				var result = await userManager.CreateAsync(adminUser, "Admin123!");
				
				if (result.Succeeded)
				{
					await userManager.AddToRoleAsync(adminUser, "Admin");
				}
			}
		}
	}
}