# EventEase Code Examples & Common Tasks

## Table of Contents
1. [Navigation Examples](#navigation-examples)
2. [Data Binding Examples](#data-binding-examples)
3. [Form Handling](#form-handling)
4. [Service Usage](#service-usage)
5. [Conditional Rendering](#conditional-rendering)
6. [Styling Patterns](#styling-patterns)

---

## Navigation Examples

### Basic Route Navigation
```csharp
// Navigate to events list
NavigationManager.NavigateTo("/");

// Navigate to event details with ID
NavigationManager.NavigateTo($"/event-details/{eventId}");

// Navigate to registration form
NavigationManager.NavigateTo($"/register/{eventId}");
```

### Using NavLink in Markup
```razor
@* Automatic active state management *@
<NavLink href="/" class="nav-link" Match="NavLinkMatch.All">
    Home
</NavLink>

<NavLink href="/events" class="nav-link">
    Browse Events
</NavLink>

<a href="/event-details/@eventId" class="btn btn-primary">
    View Details
</a>
```

### Getting Route Parameter
```csharp
@page "/event-details/{id:int}"

[Parameter]
public int Id { get; set; }

protected override async Task OnInitializedAsync()
{
    var evt = await EventService.GetEventByIdAsync(Id);
}
```

---

## Data Binding Examples

### One-Way Binding (Display Only)
```razor
@* Display event name *@
<h1>@selectedEvent?.Name</h1>

@* Display with conditional *@
<p>@(selectedEvent?.EventDate.ToString("MMMM d, yyyy") ?? "Date not available")</p>

@* Display in attributes *@
<img src="@selectedEvent?.ImageUrl" alt="@selectedEvent?.Name" />
```

### Two-Way Binding
```razor
@* Component parameter binding *@
<EventCard Event="evt" />

@* Form input binding *@
<input type="text" @bind="searchTerm" />

@* Bind with event *@
<input type="text" @bind:get="fullName" @bind:set="SetFullName" />

@code {
    private string fullName;
    
    private void SetFullName(string value)
    {
        fullName = value;
        // Additional logic here
    }
}
```

### Component Two-Way Binding Implementation
```csharp
// In child component (EventCard.razor)
[Parameter]
public Event? Event { get; set; }

[Parameter]
public EventCallback<Event> EventChanged { get; set; }

// When event changes
private async Task OnEventModified()
{
    if (Event != null)
    {
        await EventChanged.InvokeAsync(Event);
    }
}
```

### Collections and Loops
```razor
@* Display list of events *@
@foreach (var evt in filteredEvents)
{
    <div class="col-md-4">
        <EventCard Event="evt" />
    </div>
}

@* With index *@
@foreach (var (evt, index) in filteredEvents.Select((e, i) => (e, i)))
{
    <p>Event @(index + 1): @evt.Name</p>
}

@* With key for performance *@
@foreach (var evt in filteredEvents)
{
    <EventCard @key="evt.Id" Event="evt" />
}
```

---

## Form Handling

### Basic Form with Binding
```razor
<form @onsubmit="HandleSubmit">
    <div class="mb-3">
        <label for="name" class="form-label">Name</label>
        <input type="text" 
               class="form-control" 
               id="name" 
               @bind="formData.Name" 
               required />
    </div>
    
    <button type="submit" class="btn btn-primary">Submit</button>
</form>

@code {
    private FormData formData = new();
    
    private async Task HandleSubmit()
    {
        // Process form
        bool success = await ProcessRegistration(formData);
    }
    
    private class FormData
    {
        public string Name { get; set; } = string.Empty;
    }
}
```

### Form with Validation
```csharp
@code {
    private Dictionary<string, string> validationErrors = new();
    
    private async Task HandleSubmit()
    {
        validationErrors.Clear();
        
        // Validate
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            validationErrors["email"] = "Email is required";
        }
        else if (!model.Email.Contains("@"))
        {
            validationErrors["email"] = "Invalid email format";
        }
        
        // If validation failed, don't proceed
        if (validationErrors.Count > 0)
            return;
        
        // Process valid form
        await ProcessForm();
    }
}
```

### Displaying Validation Errors
```razor
<div class="mb-3">
    <label for="email" class="form-label">Email</label>
    <input type="email" 
           class="form-control @(validationErrors.ContainsKey("email") ? "is-invalid" : "")"
           id="email" 
           @bind="model.Email"
           required />
    @if (validationErrors.ContainsKey("email"))
    {
        <div class="invalid-feedback">
            @validationErrors["email"]
        </div>
    }
</div>
```

### Select Dropdown with Change Handler
```razor
<select class="form-select" @onchange="HandleCategoryChange">
    <option value="">All Categories</option>
    <option value="Corporate">Corporate</option>
    <option value="Social">Social</option>
    <option value="Workshop">Workshop</option>
</select>

@code {
    private async Task HandleCategoryChange(ChangeEventArgs e)
    {
        string? category = e.Value?.ToString();
        
        if (string.IsNullOrEmpty(category))
        {
            filteredEvents = await EventService.GetAllEventsAsync();
        }
        else
        {
            filteredEvents = await EventService.GetEventsByCategoryAsync(category);
        }
    }
}
```

---

## Service Usage

### Injecting Service
```razor
@page "/my-page"
@using EventEase.Services
@inject EventService EventService

<h1>My Page</h1>

@code {
    protected override async Task OnInitializedAsync()
    {
        // Use injected service
        var events = await EventService.GetAllEventsAsync();
    }
}
```

### Calling Service Methods
```csharp
// Get all events
List<Event> allEvents = await EventService.GetAllEventsAsync();

// Get single event
Event? evt = await EventService.GetEventByIdAsync(1);

// Filter by category
List<Event> corporateEvents = 
    await EventService.GetEventsByCategoryAsync("Corporate");

// Get upcoming only
List<Event> upcoming = await EventService.GetUpcomingEventsAsync();

// Register for event
bool success = await EventService.RegisterForEventAsync(eventId);

// Unregister from event
bool success = await EventService.UnregisterFromEventAsync(eventId);
```

### Creating a New Service
```csharp
// 1. Create service class
public class MyService
{
    public async Task<string> GetDataAsync()
    {
        // Implementation
        return "data";
    }
}

// 2. Register in Program.cs
builder.Services.AddScoped<MyService>();

// 3. Use in component
@inject MyService MyService

@code {
    protected override async Task OnInitializedAsync()
    {
        var data = await MyService.GetDataAsync();
    }
}
```

---

## Conditional Rendering

### If-Else Pattern
```razor
@if (isLoading)
{
    <div class="spinner-border"></div>
}
else if (events == null || !events.Any())
{
    <p class="alert alert-info">No events found.</p>
}
else
{
    @foreach (var evt in events)
    {
        <EventCard Event="evt" />
    }
}
```

### Conditional CSS Classes
```razor
<div class="alert @(success ? "alert-success" : "alert-danger")">
    @message
</div>

<button class="btn @(isDisabled ? "btn-secondary" : "btn-primary")" 
        disabled="@isDisabled">
    Click Me
</button>

<p class="@(isComplete ? "text-success" : "text-warning")">
    Status: @status
</p>
```

### Conditional Attributes
```razor
<button @onclick="Submit" disabled="@isSubmitting">
    @(isSubmitting ? "Loading..." : "Submit")
</button>

<input type="text" required="@isRequired" />

<div style="display: @(show ? "block" : "none")">
    Hidden content
</div>
```

### Switch Expression (C# 8+)
```csharp
string GetStatusColor(Event evt) => evt.RegisteredAttendees switch
{
    >= var max when max == evt.MaxAttendees => "danger",
    > 0.8 * evt.MaxAttendees => "warning",
    _ => "success"
};
```

---

## Styling Patterns

### Bootstrap Grid
```razor
<div class="container">
    <div class="row g-4">
        <div class="col-md-6 col-lg-4">
            @* Content *@
        </div>
    </div>
</div>

@* Responsive: 1 col on mobile, 2 on tablet, 3 on desktop *@
```

### Flexbox Utilities
```razor
@* Center content *@
<div class="d-flex justify-content-center align-items-center">
    Content
</div>

@* Space between items *@
<div class="d-flex justify-content-between">
    <span>Left</span>
    <span>Right</span>
</div>

@* Vertical stack *@
<div class="d-flex flex-column gap-3">
    <div>Item 1</div>
    <div>Item 2</div>
</div>
```

### Custom CSS with Scoped Styles
```razor
@* In .razor file *@
<div class="custom-card">
    Content
</div>

@* In .razor.css file *@
.custom-card {
    border-radius: 8px;
    background: #f8f9fa;
    padding: 1rem;
}
```

### Inline Styles
```razor
@* Simple inline style *@
<div style="padding: 1rem; background-color: #f0f0f0;">
    Content
</div>

@* Dynamic inline style *@
<div style="display: @(isVisible ? "block" : "none");">
    Conditional content
</div>

@* Style binding *@
<div style="width: @(percentage)%; background-color: @color;">
    Progress bar
</div>
```

### CSS Classes Utility
```csharp
// Helper method for conditional classes
private string GetCssClass(bool condition, string trueClass, string falseClass)
    => condition ? trueClass : falseClass;

// Usage
<div class="@GetCssClass(isActive, "btn-primary", "btn-secondary")">
    Button
</div>

// Or inline
<div class="btn @(isActive ? "btn-primary" : "btn-secondary")">
    Button
</div>
```

---

## Common Patterns

### Loading State Management
```csharp
@code {
    private bool isLoading = true;
    private List<Event>? events;
    
    protected override async Task OnInitializedAsync()
    {
        isLoading = true;
        try
        {
            events = await EventService.GetAllEventsAsync();
        }
        finally
        {
            isLoading = false;
        }
    }
}
```

### Message Notification
```csharp
@code {
    private string? message;
    private bool isSuccess = false;
    
    private async Task ShowMessage(string msg, bool success)
    {
        message = msg;
        isSuccess = success;
        
        // Auto-hide after 5 seconds
        await Task.Delay(5000);
        message = null;
    }
    
    private void ClearMessage()
    {
        message = null;
    }
}
```

### Debouncing User Input
```csharp
@code {
    private System.Timers.Timer? debounceTimer;
    
    private void OnSearchChanged(ChangeEventArgs e)
    {
        debounceTimer?.Dispose();
        debounceTimer = new(500);
        debounceTimer.AutoReset = false;
        debounceTimer.Elapsed += async (s, e) => 
        {
            await PerformSearch(e.Value?.ToString() ?? "");
        };
        debounceTimer.Start();
    }
}
```

### Null-Safe Navigation
```razor
@* Safe property access *@
<h1>@selectedEvent?.Name</h1>

@* With fallback *@
<p>@(selectedEvent?.Location ?? "Location not available")</p>

@* Conditional rendering based on null *@
@if (selectedEvent != null)
{
    <div>Event details</div>
}
```

---

## Performance Tips

### Avoid Unnecessary Rendering
```csharp
// Use @key for lists
@foreach (var item in items)
{
    <ItemComponent @key="item.Id" Item="item" />
}

// Prevent child re-renders with parameters
[ParameterAttribute(CaptureUnmatchedValues = false)]
public Dictionary<string, object> Attributes { get; set; }
```

### Optimize Data Fetching
```csharp
// Load data once during initialization
protected override async Task OnInitializedAsync()
{
    data = await service.GetDataAsync();
}

// Don't refetch on each render
protected override async Task OnParametersSetAsync()
{
    if (id != previousId)
    {
        data = await service.GetDataAsync(id);
        previousId = id;
    }
}
```

### Use Task.Delay Instead of Thread.Sleep
```csharp
// Wrong - blocks thread
Thread.Sleep(1000);

// Right - async
await Task.Delay(1000);
```

---

## Debugging Helpers

### Logging
```csharp
@inject IJSRuntime JS

@code {
    private async Task LogAsync(string message)
    {
        await JS.InvokeVoidAsync("console.log", message);
    }
}
```

### Inspect State
```csharp
// Add to @code section to inspect in debugger
private void DebugState()
{
    System.Diagnostics.Debug.WriteLine($"Events: {events?.Count}");
    System.Diagnostics.Debug.WriteLine($"IsLoading: {isLoading}");
}
```

---

## Useful Resources

- [Blazor Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor)
- [Bootstrap Documentation](https://getbootstrap.com/)
- [Bootstrap Icons](https://icons.getbootstrap.com/)
- [C# async/await](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/)
