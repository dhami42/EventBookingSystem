-- SQL Commands to Create Admin User
-- Run these commands in SQL Server Management Studio or similar tool

-- 1. First, ensure the Admin role exists
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'Admin', 'ADMIN', NEWID())
END

-- 2. Create the admin user (if it doesn't exist)
IF NOT EXISTS (SELECT * FROM AspNetUsers WHERE Email = 'Admin01@mailinator.com')
BEGIN
    INSERT INTO AspNetUsers (
        Id, 
        UserName, 
        NormalizedUserName, 
        Email, 
        NormalizedEmail, 
        EmailConfirmed, 
        PasswordHash, 
        SecurityStamp, 
        ConcurrencyStamp,
        PhoneNumberConfirmed,
        TwoFactorEnabled,
        LockoutEnabled,
        AccessFailedCount
    )
    VALUES (
        NEWID(),
        'Admin01@mailinator.com',
        'ADMIN01@MAILINATOR.COM',
        'Admin01@mailinator.com',
        'ADMIN01@MAILINATOR.COM',
        1,
        'AQAAAAIAAYagAAAAEJ8VwpBo2hsQfVkqJDb8+XiKBtM4bfgnCkNzNrZjqzG5fV8+8CQeCJzqWzMQv+LFPQ==', -- This is "Admin101@" hashed
        NEWID(),
        NEWID(),
        0,
        0,
        1,
        0
    )
END

-- 3. Add the user to the Admin role
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM AspNetUsers u, AspNetRoles r
WHERE u.Email = 'Admin01@mailinator.com' 
  AND r.Name = 'Admin'
  AND NOT EXISTS (
      SELECT 1 FROM AspNetUserRoles ur 
      WHERE ur.UserId = u.Id AND ur.RoleId = r.Id
  )

-- 4. Verify the admin user was created
SELECT 
    u.Email,
    u.EmailConfirmed,
    r.Name as Role
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON u.Id = ur.UserId
JOIN AspNetRoles r ON ur.RoleId = r.Id
WHERE u.Email = 'Admin01@mailinator.com'