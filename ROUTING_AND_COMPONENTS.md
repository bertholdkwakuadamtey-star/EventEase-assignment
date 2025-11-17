# EventEase Application Documentation

## Project Overview

EventEase is a Blazor WebAssembly application designed to allow users to browse, view details about, and register for corporate and social events. The application provides a seamless user experience with proper routing, data binding, and form validation.

---

## Architecture Overview

### Project Structure

```
EventEase/
├── Models/
│   └── Event.cs                 # Event data model
├── Services/
│   └── EventService.cs          # Mock data and business logic
├── Components/
│   ├── EventCard.razor          # Event card component
│   └── EventCard.razor.css      # Component styling
├── Pages/
│   ├── Home.razor               # Event listing page
│   ├── EventDetails.razor       # Event details page
│   └── EventRegistration.razor  # Event registration form
├── Layout/
│   ├── MainLayout.razor
│   ├── MainLayout.razor.css
│   ├── NavMenu.razor            # Navigation menu
│   └── NavMenu.razor.css
├── wwwroot/
│   └── css/
│       └── events.css           # Styling for pages
├── Program.cs                   # DI setup and app configuration
├── App.razor                    # Router configuration
└── EventEase.csproj             # Project file
```

---

## Routing Guide

### Route Paths and Navigation

#### 1. **Home / Events Listing Page**
- **Route:** `/` or `/events`
- **File:** `Pages/Home.razor`
- **Purpose:** Display all upcoming events with filtering by category
- **Features:**
  - Category filter (Corporate, Social, Workshop)
  - Event cards with quick preview
  - Responsive grid layout

**Navigation Links from this page:**
```
/event-details/{id}  → View full event details
```

#### 2. **Event Details Page**
- **Route:** `/event-details/{id:int}`
- **File:** `Pages/EventDetails.razor`
- **Route Parameter:** `id` (Event ID - integer)
- **Purpose:** Display comprehensive event information
- **Features:**
  - Event image, description, and details
  - Registration status and capacity
  - One-click registration button
  - Breadcrumb navigation

**Navigation Links from this page:**
```
/          → Back to event list
/register/{id}  → Register for event
```

#### 3. **Event Registration Page**
- **Route:** `/register/{id:int}`
- **File:** `Pages/EventRegistration.razor`
- **Route Parameter:** `id` (Event ID - integer)
- **Purpose:** Allow users to register for specific events
- **Features:**
  - Multi-field registration form
  - Client-side validation
  - Feedback messages
  - Form fields:
    - Full Name (required)
    - Email Address (required, must be valid)
    - Phone Number (required)
    - Company/Organization (optional)
    - Dietary Restrictions (optional)
    - Terms & Conditions (required checkbox)

**Navigation Links from this page:**
```
/          → Back to event list
/event-details/{id}  → Back to event details
```

---

## Data Models

### Event Model (`Models/Event.cs`)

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

## Components

### EventCard Component (`Components/EventCard.razor`)

#### Purpose
Display event information in a compact card format on the event listing page.

#### Two-Way Data Binding
```csharp
[Parameter]
public Event? Event { get; set; }

[Parameter]
public EventCallback<Event> EventChanged { get; set; }
```

#### Usage Example
```razor
<EventCard Event="evt" />
```

#### Features
- Event image with placeholder fallback
- Category badge
- Event date and time (formatted)
- Location display
- Organizer information
- Attendance progress bar
- Link to event details page

#### CSS Classes
- `.event-card` - Main card container
- `.card-img-container` - Image wrapper
- `.badge-category` - Category badge
- `.progress-bar` - Attendance progress

---

## Services

### EventService (`Services/EventService.cs`)

#### Purpose
Provides mock data and business logic for event management.

#### Available Methods

1. **GetAllEventsAsync()**
   - Returns: `Task<List<Event>>`
   - Gets all events regardless of date

2. **GetEventByIdAsync(int id)**
   - Parameter: `id` (Event ID)
   - Returns: `Task<Event?>`
   - Gets a specific event or null if not found

3. **GetEventsByCategoryAsync(string category)**
   - Parameter: `category` (Corporate, Social, Workshop)
   - Returns: `Task<List<Event>>`
   - Gets filtered events by category

4. **GetUpcomingEventsAsync()**
   - Returns: `Task<List<Event>>`
   - Gets events with dates in the future, sorted by date

5. **RegisterForEventAsync(int eventId)**
   - Parameter: `eventId` (Event ID)
   - Returns: `Task<bool>`
   - Registers user if space available
   - Increments `RegisteredAttendees`

6. **UnregisterFromEventAsync(int eventId)**
   - Parameter: `eventId` (Event ID)
   - Returns: `Task<bool>`
   - Decrements `RegisteredAttendees` if possible

#### Mock Data
The service includes 6 pre-populated events:
1. Annual Tech Conference 2025
2. Community Networking Mixer
3. Advanced C# Workshop
4. Web Development Bootcamp
5. Product Launch Celebration
6. Charity Gala Dinner

---

## Two-Way Data Binding

### Implementation in EventCard Component

The EventCard component uses Blazor's parameter binding system to support two-way updates:

```razor
@* Usage in parent component *@
<EventCard @bind-Event="event" />
```

### How It Works

1. **Parameter Declaration:**
   ```csharp
   [Parameter]
   public Event? Event { get; set; }
   
   [Parameter]
   public EventCallback<Event> EventChanged { get; set; }
   ```

2. **Data Flow:**
   - Parent component passes `Event` object
   - Component displays event data
   - Changes are synchronized back to parent

3. **Benefits:**
   - Reactive UI updates
   - Maintains single source of truth
   - Supports filtering and dynamic updates

---

## Form Validation

### EventRegistration Page Validation

Client-side validation is implemented for the registration form:

1. **Full Name:** Required field
2. **Email:** Required, must contain '@' symbol
3. **Phone:** Required field
4. **Terms:** Must be checked

#### Validation Logic
```csharp
private void ValidateForm()
{
    validationErrors.Clear();
    
    if (string.IsNullOrWhiteSpace(registrationData.FullName))
        validationErrors["fullName"] = "Full name is required";
        
    if (string.IsNullOrWhiteSpace(registrationData.Email) || 
        !registrationData.Email.Contains("@"))
        validationErrors["email"] = "Valid email is required";
        
    // ... more validation
}
```

#### User Feedback
- Invalid fields display red borders
- Error messages appear below each field
- Success message shows after submission
- Automatic redirect after successful registration

---

## Dependency Injection

### Service Registration (`Program.cs`)

```csharp
builder.Services.AddScoped<EventService>();
```

### Usage in Components
```csharp
@inject EventService EventService

// In code section
protected override async Task OnInitializedAsync()
{
    var events = await EventService.GetUpcomingEventsAsync();
}
```

---

## Styling

### CSS Files
1. **events.css** - Page-specific styles
2. **EventCard.razor.css** - Component-scoped styles
3. **NavMenu.razor.css** - Navigation styles

### Bootstrap Integration
The application uses Bootstrap 5 for responsive design:
- Grid system (`.row`, `.col-md-*`, `.col-lg-*`)
- Form controls (`.form-control`, `.form-select`)
- Buttons (`.btn`, `.btn-primary`, `.btn-success`)
- Cards (`.card`, `.card-body`)
- Badges (`.badge`)
- Progress bars (`.progress`)

---

## Best Practices Implemented

### 1. **Routing Patterns**
- ✅ Route parameters with type safety (`{id:int}`)
- ✅ Meaningful route paths
- ✅ Breadcrumb navigation
- ✅ Proper 404 handling in Router

### 2. **Data Binding**
- ✅ One-way binding for display
- ✅ Two-way binding with EventCallback
- ✅ Proper null-checking

### 3. **Form Validation**
- ✅ Client-side validation
- ✅ Clear error messages
- ✅ User feedback on success/failure

### 4. **Component Design**
- ✅ Single Responsibility Principle
- ✅ Reusable components
- ✅ Scoped CSS to prevent conflicts
- ✅ Proper parameter documentation

### 5. **Code Organization**
- ✅ Separation of concerns (Models, Services, Components, Pages)
- ✅ Consistent naming conventions
- ✅ XML documentation comments
- ✅ Async/await patterns

---

## Navigation Flow Diagram

```
Home (/)
├── Browse All Events
├── Filter by Category
└── Event Cards
    └── View Details → Event Details (/event-details/{id})
                      ├── View Attendance Status
                      ├── Register Button → Registration Form (/register/{id})
                      │                     └── Submit Form → Back to Details
                      └── Back to Events

```

---

## Future Enhancements

1. **Backend Integration**
   - Replace mock data with API calls
   - Implement actual user registration storage
   - Add authentication/authorization

2. **Features**
   - Event search functionality
   - Advanced filtering (date range, location)
   - User account dashboard
   - Event recommendations
   - Email confirmations

3. **Performance**
   - Pagination for event lists
   - Lazy loading of images
   - Caching strategies

4. **Security**
   - Input sanitization
   - CSRF protection
   - Rate limiting on registration

---

## Testing the Application

### Manual Testing Checklist

- [ ] Navigate to home page and see event list
- [ ] Filter events by category
- [ ] Click on an event card to view details
- [ ] Click register button on event details page
- [ ] Fill out registration form with valid data
- [ ] Test validation (try invalid email, missing fields)
- [ ] Submit registration and see success message
- [ ] Verify attendance count increases
- [ ] Test navigation breadcrumbs
- [ ] Test responsive design on mobile viewport

---

## Deployment

The application is a Blazor WebAssembly application. To deploy:

1. Build the project: `dotnet build`
2. Publish: `dotnet publish -c Release`
3. Deploy the contents of `bin/Release/net9.0/publish/wwwroot` to a static web host

---

## Contact & Support

For issues or questions about the EventEase application, refer to this documentation or contact the development team.
