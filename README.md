# Event Booking System

A .NET 8 MVC application for managing event bookings with Memberbase CRM integration.

## Features Implemented

### ✅ Task 1: Project Setup
- Cloned and set up the baseline project
- Created SQL Server LocalDB database
- Configured Entity Framework Core with migrations
- Set up version control with Git

### ✅ Task 2: Data Models and Database
- **Events Table**: Created with Title, Summary, EventDateTime, Location, Capacity fields
- **EventBookings Table**: Created with Event, Booker details, Date booked, Status fields
- Implemented proper Entity Framework relationships and constraints
- Added data validation attributes

### ✅ Task 3: Front-End Display
- **Event Listing Page**: Displays upcoming events with search functionality by date and text
- **Event Detail Page**: Shows complete event information with booking availability
- **Responsive Design**: Bootstrap-based UI with Font Awesome icons
- **Dark Mode**: Toggle between light and dark themes with persistent preference
- **Call to Action**: Prominent "Book Now" button for authenticated users

### ✅ Task 4: Booking Data Capture & Persistence
- **EventBookings Database Table**: Secure storage of booking details
- **Booking Form**: Partial view visible only to authenticated users
- **Server-side Validation**: Name and Email validation with proper error handling
- **Data Persistence**: Saves booking data to local database with confirmation

### ✅ Task 5: Memberbase API Integration
- **MemberbaseService**: Dedicated C# service for API interactions
- **Contact Creation**: Creates/retrieves contacts in Memberbase after local booking
- **Error Handling**: Comprehensive logging and user-friendly error messages
- **Configuration**: Secure API key management through appsettings

### ✅ Task 6: Bonus Features
- **Event Sync API**: Endpoint to retrieve and sync events from Memberbase
- **Duplicate Prevention**: Checks for existing events before adding new ones
- **API Status Endpoint**: Provides sync statistics and system status
- **Test Interface**: Built-in testing page for API integration verification

### ✅ Additional Features
- **Dark Mode**: Complete dark/light theme toggle with localStorage persistence
- **Custom Authentication**: Simple registration and login system
- **Enhanced UI**: Hover effects, smooth transitions, and improved accessibility

## Technical Architecture

### Database Schema
```sql
Events Table:
- Id (Primary Key)
- Title (nvarchar(200))
- Summary (nvarchar(max))
- EventDateTime (datetime2)
- Location (nvarchar(300))
- Capacity (int)
- CreatedAt (datetime2)

EventBookings Table:
- Id (Primary Key)
- EventId (Foreign Key)
- BookerName (nvarchar(100))
- BookerEmail (nvarchar(200))
- Note (nvarchar(500), nullable)
- BookedAt (datetime2)
- Status (nvarchar(20))
```

### Key Components

1. **Controllers**
   - `EventController`: Handles event listing and details
   - `BookingsController`: Manages booking process (requires authentication)
   - `MemberbaseSyncController`: API endpoints for Memberbase integration

2. **Services**
   - `MemberbaseService`: HTTP client service for external API calls
   - Implements retry logic and comprehensive error handling

3. **Models**
   - Domain models: `Event`, `EventBooking`
   - ViewModels: `EventListViewModel`, `EventDetailViewModel`, `BookingFormViewModel`
   - Memberbase DTOs: Request/Response models for API integration

4. **Authentication**
   - ASP.NET Core Identity integration
   - Member-only booking functionality
   - Secure user registration and login

## Configuration

### Database Connection
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventBookingSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Memberbase API Settings
```json
{
  "Memberbase": {
    "BaseUrl": "https://demo-log.memberbase-sandbox.com/api",
    "ApiKey": "[API_KEY_PROVIDED]",
    "TimeoutSeconds": 30
  }
}
```

## Running the Application

1. **Prerequisites**
   - .NET 8 SDK
   - SQL Server LocalDB
   - Visual Studio 2022 or VS Code

2. **Setup**
   ```bash
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

3. **Access**
   - Application: `https://localhost:5001`
   - Events: `https://localhost:5001/Event`
   - API Test: `https://localhost:5001/Event/TestMemberbase`

## API Endpoints

### Memberbase Integration
- `POST /api/MemberbaseSync/sync-events` - Sync events from Memberbase
- `GET /api/MemberbaseSync/sync-status` - Get sync statistics

## Testing the Integration

1. Navigate to `/Event/TestMemberbase`
2. Click "Sync Events from Memberbase" to test API integration
3. Click "Get Sync Status" to view system statistics
4. Register a new user account
5. Book an event to test the complete flow

## Security Features

- Input validation and sanitization
- SQL injection prevention through Entity Framework
- XSS protection with proper HTML encoding
- CSRF protection with anti-forgery tokens
- Secure API key management

## Error Handling

- Comprehensive logging throughout the application
- User-friendly error messages
- Graceful degradation when external services are unavailable
- Proper HTTP status codes for API responses

## Future Enhancements

- Email notifications for booking confirmations
- Event capacity management with waitlists
- Admin panel for event management
- Payment integration
- Calendar integration (iCal export)
- Mobile app support via API expansion

## Dark Mode Implementation

The application includes a complete dark mode implementation with the following features:

### Theme Toggle
- **Toggle Button**: Moon/Sun icon in the navigation bar
- **Persistent Storage**: Theme preference saved in localStorage
- **Smooth Transitions**: CSS transitions for seamless theme switching
- **System Integration**: Uses Bootstrap 5's data-bs-theme attribute

### Dark Mode Styling
- **Comprehensive Coverage**: All components styled for both themes
- **Custom CSS Variables**: Consistent color scheme across the application
- **Enhanced Readability**: Optimized contrast ratios for accessibility
- **Interactive Elements**: Hover states and focus indicators for both themes

### Technical Implementation
```javascript
// Theme persistence and toggle functionality
const savedTheme = localStorage.getItem('theme') || 'light';
htmlElement.setAttribute('data-bs-theme', savedTheme);

// Dynamic icon updates
function updateIcon(theme) {
    if (theme === 'dark') {
        darkModeIcon.className = 'fas fa-sun';
    } else {
        darkModeIcon.className = 'fas fa-moon';
    }
}
```

### CSS Custom Properties
```css
[data-bs-theme="dark"] {
    --bs-body-bg: #1a1a1a;
    --bs-body-color: #ffffff;
}

[data-bs-theme="dark"] .navbar {
    background-color: #2d2d2d !important;
    border-bottom-color: #404040 !important;
}
```

The dark mode implementation provides a modern, accessible user experience that adapts to user preferences and maintains visual consistency across all application components.