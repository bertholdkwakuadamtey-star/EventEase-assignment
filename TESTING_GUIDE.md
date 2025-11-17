# EventEase Application - Testing Guide

## Application Features to Test

### 1. Event Listing Page
**Route:** `/` or `/events`

**Features to Test:**
- [ ] Page loads successfully with event list
- [ ] Events are displayed in card format
- [ ] Filter dropdown works (All, Corporate, Social, Workshop)
- [ ] Cards show: Name, Description, Date, Location, Organizer, Progress
- [ ] "View Details" button appears on each card
- [ ] Responsive grid (3 columns on desktop, 2 on tablet, 1 on mobile)

### 2. Event Card Component
**Component:** `Components/EventCard.razor`

**Features to Test:**
- [ ] Event image displays (or placeholder if not available)
- [ ] Category badge shows correctly
- [ ] Date formatted as: "Wednesday, March 15, 2025 @ 9:00 AM"
- [ ] Location shows with proper icon
- [ ] Organizer name displays
- [ ] Attendance progress bar shows correctly:
  - Filled percentage: (RegisteredAttendees / MaxAttendees) * 100
  - Current/Max text displays
- [ ] "View Details" link navigates to `/event-details/{id}`
- [ ] Card hover effect (shadow increase, slight lift)

### 3. Event Filtering
**Location:** Home page filter dropdown

**Test Cases:**
```
1. Filter by "All Events"
   Expected: Show all upcoming events (6 events)

2. Filter by "Corporate"
   Expected: Show only corporate events (2 events)
   - Annual Tech Conference
   - Product Launch Celebration

3. Filter by "Social"
   Expected: Show only social events (2 events)
   - Community Networking Mixer
   - Charity Gala Dinner

4. Filter by "Workshop"
   Expected: Show only workshop events (2 events)
   - Advanced C# Workshop
   - Web Development Bootcamp
```

### 4. Event Details Page
**Route:** `/event-details/{id}`

**Features to Test:**
- [ ] Page loads with correct event data
- [ ] Breadcrumb navigation shows: Events > Event Details
- [ ] Event image displays large (400px height)
- [ ] Category badge shows in top-right
- [ ] Event title displays prominently
- [ ] All event details show:
  - Date & Time (formatted)
  - Location
  - Organizer
  - Attendance status
- [ ] Attendance progress bar displays with percentage
- [ ] "Event Full" warning shows if RegisteredAttendees >= MaxAttendees
- [ ] "X spots remaining" shows if space available
- [ ] "Register Now" button functional (if space available)
- [ ] "Event Full" button disabled (if at capacity)
- [ ] "Back to Events" link works
- [ ] All registration happens without page reload

**Test with Different Event IDs:**
```
- /event-details/1 → Annual Tech Conference (342/500 registered)
- /event-details/2 → Community Networking Mixer (98/150 registered)
- /event-details/3 → Advanced C# Workshop (65/75 registered)
- /event-details/4 → Web Development Bootcamp (87/100 registered)
- /event-details/5 → Product Launch Celebration (178/200 registered)
- /event-details/6 → Charity Gala Dinner (245/300 registered)
```

### 5. Event Registration Page
**Route:** `/register/{id}`

**Form Fields to Test:**
- [ ] Full Name (required)
  - Empty: Shows "Full name is required"
  - Valid: Accepts any text
- [ ] Email Address (required, must be valid)
  - Empty: Shows "Valid email is required"
  - No @: Shows "Valid email is required"
  - Valid: Accepts email@example.com
- [ ] Phone Number (required)
  - Empty: Shows "Phone number is required"
  - Valid: Accepts any digits/formatting
- [ ] Company/Organization (optional)
  - Works with or without input
- [ ] Dietary Restrictions (optional)
  - Works with or without input
- [ ] Agree to Terms (required checkbox)
  - Unchecked: Shows "You must agree to terms"
  - Checked: Allows submission

**Form Submission Test:**
1. Fill all required fields correctly
2. Click "Complete Registration" button
3. Verify:
   - [ ] Button shows loading spinner
   - [ ] Success message displays
   - [ ] Event's RegisteredAttendees increases by 1
   - [ ] Auto-redirects to event details after 2 seconds
4. Back on event details page:
   - [ ] Attendance count increases
   - [ ] Progress bar updates

**Form Validation Tests:**
```
Test Case 1: Missing Full Name
- Leave full name empty
- Click submit
- Expected: Error message, no submission

Test Case 2: Invalid Email
- Enter: "notanemail"
- Expected: Error message

Test Case 3: Missing Terms Agreement
- Don't check terms checkbox
- Click submit
- Expected: Error message, terms field highlighted

Test Case 4: Valid Submission
- Fill all required fields
- Check terms agreement
- Click submit
- Expected: Success message, redirect to details page
```

### 6. Navigation Testing
**Breadcrumb Navigation:**
- [ ] Home page: No breadcrumb
- [ ] Event Details page: Events > Event Details
- [ ] Registration page: Events > Event Details > Registration

**Navigation Links:**
```
Home (/) 
├── Event Card → /event-details/{id} ✓
├── Filter works ✓
└── Nav menu "Browse Events" → /events ✓

Event Details (/event-details/{id})
├── Back to Events → / ✓
├── Register Now → /register/{id} ✓
└── Breadcrumb Events → / ✓

Registration (/register/{id})
├── Cancel button → /event-details/{id} ✓
├── Breadcrumb navigation ✓
└── Auto-redirect after submit → /event-details/{id} ✓
```

### 7. Navigation Menu Testing
**NavMenu Component:**
- [ ] Menu shows "EventEase" with calendar icon
- [ ] "Home" link navigates to `/`
- [ ] "Browse Events" link navigates to `/events`
- [ ] Menu toggle works on mobile
- [ ] Old Counter and Weather links still work (or can be removed)

### 8. Responsive Design Testing
**Desktop (1200px+):**
- [ ] 3-column event grid
- [ ] Card hover effects visible
- [ ] Sticky registration sidebar on details page
- [ ] Form layout is horizontal-friendly

**Tablet (768px - 1199px):**
- [ ] 2-column event grid
- [ ] Touch-friendly buttons
- [ ] Form still readable

**Mobile (< 768px):**
- [ ] 1-column event grid
- [ ] Menu collapses to hamburger
- [ ] Sticky sidebar becomes normal layout
- [ ] Form is stacked vertically
- [ ] Buttons are full width

### 9. Data Binding Test
**Two-Way Binding in Event Card:**
- [ ] Event object passed to component
- [ ] Component displays all fields correctly
- [ ] Changes in parent reflect in component
- [ ] No infinite loops or performance issues

**Event Filtering Re-binding:**
- [ ] Select category filter
- [ ] Cards update immediately
- [ ] New cards displayed
- [ ] Filtered event count correct

### 10. Error Handling
**Test Cases:**
```
1. Navigate to /event-details/999 (non-existent)
   Expected: "Event not found" message with back link

2. Navigate to /register/999 (non-existent)
   Expected: "Event not found" message with back link

3. Navigate to /invalid-route
   Expected: 404 "Not found" page from router

4. Fill registration form with at-capacity event
   Expected: "Event Full" button shown, no registration allowed
```

### 11. Event Service Tests
**Mock Data Verification:**
```
GetAllEventsAsync():
- Expected: 6 events returned
- Verify: IDs 1-6 present

GetUpcomingEventsAsync():
- Expected: Events sorted by date ascending
- Verify: No past events returned

GetEventByIdAsync(1):
- Expected: Event with Id=1
- Verify: Name = "Annual Tech Conference 2025"

GetEventsByCategoryAsync("Corporate"):
- Expected: 2 events
- Verify: Annual Tech Conference, Product Launch

GetEventsByCategoryAsync("Workshop"):
- Expected: 2 events
- Verify: C# Workshop, Web Dev Bootcamp

RegisterForEventAsync(1):
- Expected: RegisteredAttendees increases
- Verify: Can register until MaxAttendees reached
```

### 12. Styling Tests
- [ ] Bootstrap classes applied correctly
- [ ] Custom CSS (events.css) loads without conflicts
- [ ] Component-scoped CSS doesn't leak
- [ ] Icons display correctly (Bootstrap Icons)
- [ ] Colors are consistent
- [ ] Spacing/margins look good

## Browser Compatibility Testing
- [ ] Chrome/Edge (latest)
- [ ] Firefox (latest)
- [ ] Safari (if available)

## Performance Testing
- [ ] Page load time < 3 seconds
- [ ] No memory leaks on navigation
- [ ] Smooth scrolling
- [ ] Button clicks are responsive
- [ ] Form submission doesn't freeze UI

## Accessibility Testing
- [ ] All buttons have proper labels
- [ ] Form labels associated with inputs
- [ ] Keyboard navigation works
- [ ] Color contrast sufficient
- [ ] Alt text on images

## Test Data Reference

### Event 1
- ID: 1
- Name: Annual Tech Conference 2025
- Date: March 15, 2025 9:00 AM
- Location: Convention Center, New York, NY
- Category: Corporate
- Registered: 342/500
- Organizer: Tech Innovations Inc.

### Event 2
- ID: 2
- Name: Community Networking Mixer
- Date: February 28, 2025 6:00 PM
- Location: Downtown Lounge, San Francisco, CA
- Category: Social
- Registered: 98/150
- Organizer: Community Builders

*(See EventService.cs for complete mock data)*

---

## Testing Checklist

- [ ] All 12 feature areas tested
- [ ] No console errors
- [ ] No unhandled exceptions
- [ ] Navigation works both ways
- [ ] Data persists across navigation
- [ ] Form validation prevents invalid submissions
- [ ] Success messages display correctly
- [ ] Mobile responsive on all breakpoints
- [ ] Accessibility features working
- [ ] Performance acceptable

---

## Debugging Tips

1. **Browser DevTools**
   - Press F12 to open
   - Check Console tab for errors
   - Network tab shows request status

2. **Blazor Debugging**
   - Open browser's Inspector
   - Look for JavaScript console errors
   - Check Network tab for .wasm file loads

3. **Form Issues**
   - Check that @bind is used correctly
   - Verify field names match parameter names
   - Look for validation rule conflicts

4. **Navigation Issues**
   - Check browser URL matches expected route
   - Verify route parameters are correct type
   - Look for 404 errors in console

5. **Styling Issues**
   - Check that CSS files are referenced
   - Look for CSS conflicts in DevTools
   - Verify Bootstrap is loaded

---

## Known Mock Data Limitations

- All events are in the future (no past events)
- Event count is fixed (6 events)
- No persistent storage (refreshing resets registration count)
- Image URLs are placeholders
- No email sending on registration

---

## Future Testing Considerations

When backend is implemented:
- [ ] Test with real database data
- [ ] Test user authentication
- [ ] Test email confirmations
- [ ] Test duplicate registration prevention
- [ ] Test concurrent registrations
- [ ] Test API error handling
- [ ] Test data persistence across sessions
