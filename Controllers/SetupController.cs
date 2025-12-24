using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EventBookingSystem.Controllers
{
    public class SetupController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SetupController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: /Setup/CreateAdmin
        public async Task<IActionResult> CreateAdmin()
        {
            try
            {
                // Ensure Admin role exists
                if (!await _roleManager.RoleExistsAsync("Admin"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                // Create the admin user
                var adminEmail = "Admin01@mailinator.com";
                var adminUser = await _userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(adminUser, "Admin101@");

                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(adminUser, "Admin");
                        return Json(new { 
                            success = true, 
                            message = "Admin user created successfully!",
                            email = adminEmail,
                            password = "Admin101@",
                            loginUrl = Url.Action("Login", "Account")
                        });
                    }
                    else
                    {
                        return Json(new { 
                            success = false, 
                            message = "Failed to create user: " + string.Join(", ", result.Errors.Select(e => e.Description))
                        });
                    }
                }
                else
                {
                    // User exists, make sure they're admin
                    if (!await _userManager.IsInRoleAsync(adminUser, "Admin"))
                    {
                        await _userManager.AddToRoleAsync(adminUser, "Admin");
                    }

                    return Json(new { 
                        success = true, 
                        message = "Admin user already exists and has been confirmed as admin!",
                        email = adminEmail,
                        password = "Admin101@",
                        loginUrl = Url.Action("Login", "Account")
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = "Error: " + ex.Message 
                });
            }
        }
    }
}