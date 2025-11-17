# EventEase - Event Management Web Application

![EventEase](https://via.placeholder.com/1200x300?text=EventEase+Event+Management)

## 📖 Overview

**EventEase** is a modern Blazor WebAssembly application designed to help users browse, discover, and register for corporate and social events. Built with .NET 9.0 and Bootstrap 5, it provides a seamless user experience with responsive design and intuitive navigation.

### 🎯 Key Features

✅ **Event Browsing**
- View all upcoming events in an attractive card layout
- Filter events by category (Corporate, Social, Workshop)
- Responsive grid that adapts to all screen sizes

✅ **Event Management**
- Detailed event information pages
- Real-time attendance tracking
- Visual progress bars showing capacity status
- Event details include date, location, organizer, and description

✅ **User Registration**
- Simple and intuitive registration form
- Client-side form validation
- Email format verification
- Terms and conditions acceptance
- Success confirmations and auto-redirect

✅ **Routing & Navigation**
- Type-safe routing with route parameters
- Breadcrumb navigation for orientation
- Navigation menu with active state indicators
- 404 handling for missing events

✅ **Two-Way Data Binding**
- Component parameter binding with EventCallback
- Form input binding with @bind directive
- Reactive UI updates without page reloads

---

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK ([Download](https://dotnet.microsoft.com/download))
- Visual Studio Code or Visual Studio 2022
- Modern web browser

### Clone & Setup
```bash
# Clone or extract the project
cd EventEase

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### Access the Application
Open your browser and navigate to:
```
https://localhost:5001
```

---

## 📁 Project Structure

```
EventEase/
├── Models/
│   └── Event.cs                          # Event data model
├── Services/
│   └── EventService.cs                   # Business logic with mock data
├── Components/
│   ├── EventCard.razor                   # Reusable event card component
│   └── EventCard.razor.css               # Component-scoped styles
├── Pages/
│   ├── Home.razor                        # Event listing page
│   ├── EventDetails.razor                # Event details page
│   ├── EventRegistration.razor           # Registration form page
│   ├── Counter.razor                     # Demo counter page
│   └── Weather.razor                     # Demo weather page
├── Layout/
│   ├── MainLayout.razor                  # Main layout wrapper
│   ├── NavMenu.razor                     # Navigation menu
│   ├── MainLayout.razor.css              # Layout styles
│   └── NavMenu.razor.css                 # Navigation styles
├── wwwroot/
│   ├── css/
│   │   ├── app.css                       # Global application styles
│   │   └── events.css                    # Page-specific styles
│   └── index.html                        # HTML entry point
├── Program.cs                            # DI container setup
├── App.razor                             # Router configuration
└── Documentation/
    ├── PROJECT_SUMMARY.md                # High-level project overview
    ├── ROUTING_AND_COMPONENTS.md         # Complete routing documentation
    ├── ROUTING_QUICK_REFERENCE.md        # Quick routing reference
    ├── CODE_EXAMPLES.md                  # Code patterns and examples
    ├── TESTING_GUIDE.md                  # Testing procedures
    ├── DEVELOPER_GUIDE.md                # Developer maintenance guide
    └── README.md                         # This file
```

---

## 🛣️ Routes & Navigation

| Route | Page | Purpose |
|-------|------|---------|
| `/` | Home.razor | Event listing with filter |
| `/events` | Home.razor | Event listing (alias) |
| `/event-details/{id}` | EventDetails.razor | Event details page |
| `/register/{id}` | EventRegistration.razor | Event registration form |

### Navigation Flow
```
Home (/) 
├── Browse events in grid
├── Filter by category
└── Click event card → Event Details (/event-details/{id})
                      ├── View full info
                      ├── Register → Registration Form (/register/{id})
                      └── Back to Events → /
```

---

## 🎨 Components

### EventCard Component
**File**: `Components/EventCard.razor`

A reusable card component that displays event information in a compact format.

**Features**:
- Event image with placeholder fallback
- Category badge
- Event date and time (formatted)
- Location with icon
- Organizer information
- Attendance progress bar
- "View Details" link
- Responsive design
- Hover animations

**Usage**:
```razor
<EventCard Event="evt" />
```

**Data Binding**:
```csharp
[Parameter]
public Event? Event { get; set; }

[Parameter]
public EventCallback<Event> EventChanged { get; set; }
```

---

## 💾 Data Model

### Event Class
Located in `Models/Event.cs`

```csharp
public class Event
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime EventDate { get; set; }
    public string Location { get; set; }
    public string Category { get; set; }  // Corporate, Social, Workshop
    public int MaxAttendees { get; set; }
    public int RegisteredAttendees { get; set; }
    public string Organizer { get; set; }
    public string ImageUrl { get; set; }
}
```

---

## 🔧 Services

### EventService
Located in `Services/EventService.cs`

Provides business logic and mock data for event management.

**Available Methods**:

```csharp
// Get all events
Task<List<Event>> GetAllEventsAsync()

// Get single event
Task<Event?> GetEventByIdAsync(int id)

// Filter by category
Task<List<Event>> GetEventsByCategoryAsync(string category)

// Get upcoming events (sorted by date)
Task<List<Event>> GetUpcomingEventsAsync()

// Register for event
Task<bool> RegisterForEventAsync(int eventId)

// Unregister from event
Task<bool> UnregisterFromEventAsync(int eventId)
```

**Mock Data**: 6 pre-populated events (see `EventService.cs`)

---

## 📋 Features Deep Dive

### 1. Event Listing Page
**Route**: `/` or `/events`

- Displays all upcoming events in responsive grid
- Category filter (All, Corporate, Social, Workshop)
- Loading state with spinner
- Empty state message if no events
- Event cards with quick preview
- Navigation to event details

### 2. Event Details Page
**Route**: `/event-details/{id:int}`

- Complete event information
- Large event image
- Category badge
- Date, time, and location
- Organizer details
- Attendance status with progress bar
- Capacity warning if at limit
- Quick registration button
- Breadcrumb navigation
- Sticky registration sidebar (desktop)

### 3. Event Registration Page
**Route**: `/register/{id:int}`

**Form Fields**:
- Full Name (required)
- Email Address (required, validated)
- Phone Number (required)
- Company/Organization (optional)
- Dietary Restrictions (optional)
- Terms & Conditions (required checkbox)

**Validation**:
- Client-side validation
- Real-time feedback
- Error messages below fields
- Invalid fields highlighted in red
- Submit disabled until valid

**Submission**:
- Loading spinner during submission
- Success message displayed
- Auto-redirect to event details after 2 seconds
- Attendance count updated

---

## 🎯 Two-Way Data Binding

### Component Binding
Parent passes event to child component:
```razor
<EventCard Event="evt" />
```

Child component parameter declaration:
```csharp
[Parameter]
public Event? Event { get; set; }

[Parameter]
public EventCallback<Event> EventChanged { get; set; }
```

### Form Binding
```razor
<input type="text" @bind="formData.FullName" />
<input type="email" @bind="formData.Email" />
<select @bind="category">
    <option value="Corporate">Corporate</option>
    <option value="Social">Social</option>
    <option value="Workshop">Workshop</option>
</select>
```

---

## 🎨 Styling

### Framework
- **Bootstrap 5**: Responsive grid, components, and utilities
- **Bootstrap Icons**: SVG icons for UI elements
- **Custom CSS**: Component and page-specific styles

### Responsive Breakpoints
- Mobile: < 768px (1 column)
- Tablet: 768px - 1199px (2 columns)
- Desktop: ≥ 1200px (3 columns)

### CSS Files
- `wwwroot/css/app.css` - Global application styles
- `wwwroot/css/events.css` - Page and form styles
- `Components/EventCard.razor.css` - Component-scoped styles
- `Layout/NavMenu.razor.css` - Navigation styles

---

## 🧪 Testing

Comprehensive testing guide available in `TESTING_GUIDE.md`

**Quick Test**:
1. Navigate to home page
2. Verify 6 events display
3. Filter by "Corporate" - should show 2 events
4. Click event card → should navigate to details
5. Click "Register Now" → should navigate to registration form
6. Fill form and submit → should show success message

**Test Scenarios Included**:
- ✅ Feature testing (all 12 areas)
- ✅ Validation testing
- ✅ Navigation testing
- ✅ Responsive design testing
- ✅ Data binding testing
- ✅ Error handling
- ✅ Service testing

---

## 🔒 Security

### Current Implementation
- ✅ Client-side form validation
- ✅ Input sanitization (Blazor default)
- ✅ No sensitive data in URLs
- ✅ Type-safe routing

### Future Enhancements
- [ ] Server-side validation
- [ ] User authentication
- [ ] Authorization checks
- [ ] HTTPS enforcement
- [ ] CORS configuration
- [ ] Rate limiting

---

## 📊 Mock Data

### Included Events

**1. Annual Tech Conference 2025**
- Date: March 15, 2025, 9:00 AM
- Location: Convention Center, New York, NY
- Category: Corporate
- Capacity: 500/342 registered

**2. Community Networking Mixer**
- Date: February 28, 2025, 6:00 PM
- Location: Downtown Lounge, San Francisco, CA
- Category: Social
- Capacity: 150/98 registered

**3. Advanced C# Workshop**
- Date: February 20, 2025, 10:00 AM
- Location: Tech Hub, Seattle, WA
- Category: Workshop
- Capacity: 75/65 registered

**4. Web Development Bootcamp**
- Date: March 1, 2025, 9:00 AM
- Location: Education Center, Boston, MA
- Category: Workshop
- Capacity: 100/87 registered

**5. Product Launch Celebration**
- Date: February 25, 2025, 5:00 PM
- Location: Skyline Lounge, Chicago, IL
- Category: Corporate
- Capacity: 200/178 registered

**6. Charity Gala Dinner**
- Date: April 12, 2025, 7:00 PM
- Location: Grand Ballroom, Miami, FL
- Category: Social
- Capacity: 300/245 registered

---

## 🚀 Deployment

### Build for Production
```bash
dotnet publish -c Release -o ./publish
```

### Deploy to Azure Static Web Apps
1. Push to GitHub repository
2. Create Static Web App resource in Azure
3. Connect to GitHub repository
4. Azure automatically builds and deploys

### Deploy to Other Hosts
1. Run publish command above
2. Copy contents of `publish/wwwroot` to hosting
3. Configure web server for SPA routing
4. Test all routes work correctly

---

## 🔄 Development Workflow

### Adding a New Feature
1. Create feature branch: `git checkout -b feature/feature-name`
2. Implement feature following project structure
3. Test thoroughly
4. Update documentation
5. Submit pull request
6. Merge to main after review

### Making Changes
1. Keep components small and focused
2. Follow naming conventions
3. Add XML documentation comments
4. Test on multiple browsers/devices
5. Update relevant documentation

### Debugging
- Open browser DevTools (F12)
- Check Console tab for errors
- Use Debug.WriteLine() for logging
- Check Network tab for API calls
- Inspect elements for styling issues

---

## 📚 Documentation

Comprehensive documentation available:

1. **PROJECT_SUMMARY.md** - High-level overview
2. **ROUTING_AND_COMPONENTS.md** - Detailed routing guide
3. **ROUTING_QUICK_REFERENCE.md** - Quick reference
4. **CODE_EXAMPLES.md** - Code patterns
5. **TESTING_GUIDE.md** - Testing procedures
6. **DEVELOPER_GUIDE.md** - Maintenance guide

---

## 🆘 Troubleshooting

### Page won't load
- Check browser console for errors (F12)
- Verify application is running (dotnet run)
- Clear browser cache (Ctrl+Shift+Del)

### Events not displaying
- Verify EventService is registered in Program.cs
- Check network tab for API errors
- Ensure mock data is populated

### Navigation not working
- Verify route path matches exactly
- Check parameter types (`:int`)
- Look for JavaScript errors in console

### Styling not applied
- Clear browser cache
- Check CSS files are referenced
- Verify Bootstrap is loaded
- Check browser DevTools for CSS errors

### Form validation not working
- Check @bind directives are correct
- Verify validation logic
- Check error messages are displayed
- Look for JavaScript errors

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make changes following conventions
4. Test thoroughly
5. Update documentation
6. Submit pull request

---

## 📞 Support

For questions or issues:

1. Check the documentation files
2. Review CODE_EXAMPLES.md for patterns
3. Check TESTING_GUIDE.md for test cases
4. Review Blazor documentation: https://docs.microsoft.com/aspnet/core/blazor

---

## 📄 License

EventEase © 2025. All rights reserved.

---

## 🎉 Getting Started Next Steps

1. ✅ Run `dotnet run` to start the application
2. ✅ Open `https://localhost:5001` in your browser
3. ✅ Browse events on the home page
4. ✅ Test filtering by category
5. ✅ Click an event card to view details
6. ✅ Test the registration form
7. ✅ Review documentation files
8. ✅ Explore the codebase

---

## 📈 Future Roadmap

### Phase 2 - Backend Integration
- [ ] REST API endpoints
- [ ] Database integration
- [ ] User authentication
- [ ] Email confirmations

### Phase 3 - Advanced Features
- [ ] Event search
- [ ] Advanced filtering
- [ ] User dashboard
- [ ] Event ratings
- [ ] Calendar view

### Phase 4 - Performance & Scale
- [ ] Pagination
- [ ] Lazy loading
- [ ] Caching strategies
- [ ] Performance optimization

---

**Version**: 1.0  
**Created**: November 16, 2025  
**Framework**: Blazor WebAssembly (.NET 9.0)  
**UI Framework**: Bootstrap 5  

---

**Happy coding! 🚀**
