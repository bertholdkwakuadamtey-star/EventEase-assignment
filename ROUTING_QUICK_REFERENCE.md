# EventEase Routing Quick Reference

## Routes Overview

| Route | Component | Purpose | Route Parameter |
|-------|-----------|---------|-----------------|
| `/` | Home.razor | Event listing and filtering | None |
| `/events` | Home.razor | Event listing (alias) | None |
| `/event-details/{id}` | EventDetails.razor | Event details and quick register | `id:int` |
| `/register/{id}` | EventRegistration.razor | Full registration form | `id:int` |

## Navigation Paths

### From Home Page (/)
```
Home/Events → Click Event Card → /event-details/{id}
           → Click Register Now → /register/{id}
```

### From Event Details (/event-details/{id})
```
Event Details → Click Register → /register/{id}
             → Click Back → /
```

### From Registration (/register/{id})
```
Registration → Click Cancel → /event-details/{id}
            → Submit Form → /event-details/{id} (auto-redirect)
```

## Route Parameter Syntax

### Type-Safe Routing
```razor
@* Route definition with constraint *@
@page "/event-details/{id:int}"

@* Parameter property *@
[Parameter]
public int Id { get; set; }

@* Navigation with parameter *@
NavigationManager.NavigateTo($"/event-details/{eventId}");
```

### Passing Parameters via Links
```razor
@* In Razor markup *@
<a href="/event-details/@eventId">View Details</a>

@* From component with @inject *@
<NavLink href="@($"/event-details/{evt.Id}")">View</NavLink>
```

## Best Practices

✅ **DO:**
- Use route constraints for type safety (`{id:int}`)
- Provide breadcrumb navigation for orientation
- Create meaningful route paths
- Use NavLink component for internal navigation
- Handle 404 cases gracefully

❌ **DON'T:**
- Use query strings for main navigation parameters
- Create overly nested routes
- Pass large objects through routes (use services instead)
- Navigate without checking if resource exists

## Common Patterns

### Navigation Manager
```csharp
@inject NavigationManager NavigationManager

// Navigate to route with parameter
NavigationManager.NavigateTo($"/event-details/{id}");

// Go back (uses history)
NavigationManager.NavigateTo("/");
```

### NavLink Component
```razor
@* Automatic active state management *@
<NavLink href="/" Match="NavLinkMatch.All">
    Home
</NavLink>

<NavLink href="/events">
    Events
</NavLink>
```

### Handling Route Parameters
```csharp
@page "/event-details/{id:int}"

[Parameter]
public int Id { get; set; }

protected override async Task OnInitializedAsync()
{
    var evt = await EventService.GetEventByIdAsync(Id);
}
```

## URL Examples

### Valid URLs
- `https://localhost:5000/` - Home page
- `https://localhost:5000/events` - Events listing
- `https://localhost:5000/event-details/1` - Event #1 details
- `https://localhost:5000/register/1` - Register for event #1

### Invalid URLs
- `https://localhost:5000/event-details/abc` - Fails constraint (not int)
- `https://localhost:5000/event-details/99` - Shows "Not found" message

## Debugging Routing Issues

1. **Check route definition matches exactly**
   - Route path must match page directive
   - Parameter names must match property names

2. **Verify type constraints**
   - Use `:int` for integer IDs
   - Use `:string` for string values
   - Route constraint mismatch causes 404

3. **Test in browser**
   - Direct URL entry
   - Navigation links
   - Navigation manager calls

4. **Check console errors**
   - Browser developer tools (F12)
   - Network tab for failed requests
   - Console for JavaScript errors

## Performance Tips

1. **Lazy Load Data**
   - Only fetch event details when page loads
   - Use `OnInitializedAsync()` not `OnInitialized()`

2. **Efficient Filtering**
   - Filter on client if data is small
   - Use service methods for filtered results

3. **Optimize Re-renders**
   - Use `@key` directive with lists
   - Avoid unnecessary StateHasChanged calls

## Security Considerations

1. **Route Parameter Validation**
   - Always validate ID exists in service
   - Return appropriate 404 if not found

2. **Input Sanitization**
   - Sanitize any user input from forms
   - Validate before processing

3. **Authorization** (Future)
   - Will need role-based routing
   - Implement when backend authentication added
