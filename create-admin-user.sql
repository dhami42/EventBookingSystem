-- Manual Admin User Creation Script
-- Run this in SQL Server Management Studio or similar tool if the seeding didn't work

-- First, check if admin user exists
SELECT * FROM AspNetUsers WHERE Email = 'admin@eventbooking.com';

-- If no results, the user wasn't created. You can either:
-- 1. Register a new user through the web interface, then manually add to Admin role
-- 2. Or restart the application to trigger the seeding again

-- To manually add a user to Admin role (replace 'USER_ID' with actual user ID):
-- INSERT INTO AspNetUserRoles (UserId, RoleId) 
-- SELECT 'USER_ID', Id FROM AspNetRoles WHERE Name = 'Admin';