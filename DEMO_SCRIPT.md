# Event Booking System - Demo Video Script

## 🎬 **Demo Video Script (2-5 minutes)**

### **Introduction (15 seconds)**
"Hi, I'm demonstrating the Event Booking System I built for the Senior Internet technical test. This is a complete .NET 8 MVC application with Memberbase CRM integration."

### **1. Creating Event in Admin System (45 seconds)**
**Action Steps:**
1. Navigate to `http://localhost:5044`
2. Login as admin: `admin@test.com` / `Admin123!`
3. Click "Admin Dashboard" in navigation
4. Click "Create New Event" button
5. Fill out event form:
   - Title: "Tech Conference 2025"
   - Description: "Annual technology conference featuring latest trends"
   - Date: [Select future date]
   - Location: "Convention Center, Dublin"
   - Capacity: 100
6. Click "Create Event"
7. Show success message and return to dashboard

**Narration:**
"First, I'll login as an administrator and create a new event. The admin system provides a modern dashboard with statistics and event management. I'll create a tech conference event with all required details. Notice the form validation and modern UI design."

### **2. Front-End Display (30 seconds)**
**Action Steps:**
1. Navigate to main events page
2. Show responsive event listing
3. Use search functionality (search for "Tech")
4. Click on the newly created event
5. Show event details page
6. Demonstrate dark mode toggle
7. Show "Book Now" button (requires login)

**Narration:**
"Here's the public-facing event listing with search functionality. The design is fully responsive and includes dark mode support. Event details show all information with a prominent booking call-to-action."

### **3. User Booking Process (60 seconds)**
**Action Steps:**
1. Logout from admin account
2. Register new user account:
   - Name: "John Doe"
   - Email: "john.doe@example.com"
   - Password: "User123!"
3. Login with new account
4. Navigate to event details
5. Click "Book Now"
6. Fill booking form:
   - Name: "John Doe"
   - Email: "john.doe@example.com"
   - Note: "Looking forward to attending"
7. Submit booking
8. Show confirmation page with booking details

**Narration:**
"Now I'll demonstrate the user booking flow. First, I'll register a new user account, then book the event. The booking form includes validation and is only accessible to authenticated users. After submission, users receive a confirmation with booking details."

### **4. Memberbase Integration (45 seconds)**
**Action Steps:**
1. Login back as admin
2. Navigate to Admin Dashboard
3. Click "View Bookings" for the event
4. Show booking appears in admin system
5. Navigate to Memberbase test page (`/Event/TestMemberbase`)
6. Click "Test Create Contact" 
7. Show API response with contact creation
8. Explain that booking automatically creates contact in Memberbase

**Narration:**
"The booking automatically integrates with Memberbase CRM. In the admin panel, I can see all bookings for each event. The system also includes API testing functionality. When a user books an event, their contact information is automatically created or updated in Memberbase, ensuring seamless CRM integration."

### **5. Additional Features Showcase (15 seconds)**
**Action Steps:**
1. Show admin event editing
2. Demonstrate booking export functionality
3. Show responsive design on different screen sizes
4. Highlight modern UI elements

**Narration:**
"The system includes additional features like event editing, booking management with CSV export, and a modern responsive design that works perfectly on all devices."

### **Conclusion (10 seconds)**
"This completes the demonstration of all required features: event creation, front-end display, user booking, and Memberbase integration. The system is production-ready with modern design and comprehensive functionality."

---

## 🎥 **Recording Setup Instructions**

### **Before Recording:**
1. **Start Application**: `dotnet run`
2. **Clear Browser Data**: Fresh session for clean demo
3. **Prepare Test Data**: Have sample event details ready
4. **Check Audio**: Ensure clear microphone setup
5. **Screen Resolution**: Set to 1920x1080 for best quality

### **Recording Tools:**
- **Loom** (recommended): https://loom.com
- **OBS Studio**: Free screen recording
- **Windows Game Bar**: Built-in Windows recorder (Win + G)

### **Recording Tips:**
- **Speak Clearly**: Explain each action as you perform it
- **Smooth Navigation**: Practice the flow beforehand
- **Show Results**: Pause to highlight successful operations
- **Professional Pace**: Not too fast, not too slow
- **Error Handling**: If something goes wrong, explain and continue

### **Video Structure:**
1. **Title Slide**: "Event Booking System - Technical Demo"
2. **Live Demo**: Follow script above
3. **Summary Slide**: "All Requirements Completed Successfully"

---

## 📋 **Demo Checklist**

### **✅ Required Demonstrations:**
- [ ] Creating and publishing a new Event (Admin System)
- [ ] The live front-end display (Event Listing & Details)
- [ ] A successful booking submission by a logged-in user
- [ ] The booking appearing in system (Admin View + Memberbase Integration)

### **✅ Additional Value-Add Demonstrations:**
- [ ] Modern responsive design
- [ ] Dark mode functionality
- [ ] Admin dashboard with statistics
- [ ] Role-based access control
- [ ] Search and filtering capabilities
- [ ] Booking management and export

### **✅ Technical Highlights to Mention:**
- [ ] .NET 8 MVC architecture
- [ ] Entity Framework Core with LocalDB
- [ ] ASP.NET Core Identity with roles
- [ ] Bootstrap 5 responsive design
- [ ] Memberbase API integration
- [ ] Modern UI/UX with dark mode

---

## 🎯 **Success Criteria**

Your demo should clearly show:
1. **Complete Workflow**: From event creation to booking confirmation
2. **Professional Quality**: Modern, polished user interface
3. **Technical Competence**: Proper error handling and validation
4. **Integration Success**: Memberbase API working correctly
5. **User Experience**: Intuitive navigation and clear feedback

The demo will demonstrate that you've successfully delivered a production-ready Event Booking System that exceeds the basic requirements with modern design and comprehensive functionality.