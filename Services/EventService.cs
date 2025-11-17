using EventEase.Models;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Services
{
    /// <summary>
    /// Service for managing events data
    /// </summary>
    public class EventService
    {
        /// <summary>
        /// Mock data for events
        /// </summary>
        private readonly List<Event> _events = new()
        {
            new Event
            {
                Id = 1,
                Name = "Annual Tech Conference 2025",
                Description = "Join us for the biggest tech conference of the year featuring industry leaders and cutting-edge innovations.",
                EventDate = new DateTime(2025, 3, 15, 9, 0, 0),
                Location = "Convention Center, New York, NY",
                Category = "Corporate",
                MaxAttendees = 500,
                RegisteredAttendees = 342,
                Organizer = "Tech Innovations Inc.",
                ImageUrl = "https://via.placeholder.com/300x200?text=Tech+Conference"
            },
            new Event
            {
                Id = 2,
                Name = "Community Networking Mixer",
                Description = "Connect with professionals from various industries in a relaxed and friendly environment.",
                EventDate = new DateTime(2025, 2, 28, 18, 0, 0),
                Location = "Downtown Lounge, San Francisco, CA",
                Category = "Social",
                MaxAttendees = 150,
                RegisteredAttendees = 98,
                Organizer = "Community Builders",
                ImageUrl = "https://via.placeholder.com/300x200?text=Networking"
            },
            new Event
            {
                Id = 3,
                Name = "Advanced C# Workshop",
                Description = "Learn advanced C# programming techniques and best practices from expert instructors.",
                EventDate = new DateTime(2025, 2, 20, 10, 0, 0),
                Location = "Tech Hub, Seattle, WA",
                Category = "Workshop",
                MaxAttendees = 75,
                RegisteredAttendees = 65,
                Organizer = "Code Academy",
                ImageUrl = "https://via.placeholder.com/300x200?text=CSharp+Workshop"
            },
            new Event
            {
                Id = 4,
                Name = "Web Development Bootcamp",
                Description = "Intensive bootcamp covering modern web development frameworks and tools.",
                EventDate = new DateTime(2025, 3, 1, 9, 0, 0),
                Location = "Education Center, Boston, MA",
                Category = "Workshop",
                MaxAttendees = 100,
                RegisteredAttendees = 87,
                Organizer = "Dev School",
                ImageUrl = "https://via.placeholder.com/300x200?text=Web+Dev+Bootcamp"
            },
            new Event
            {
                Id = 5,
                Name = "Product Launch Celebration",
                Description = "Celebrate the launch of our groundbreaking product with drinks, food, and live entertainment.",
                EventDate = new DateTime(2025, 2, 25, 17, 0, 0),
                Location = "Skyline Lounge, Chicago, IL",
                Category = "Corporate",
                MaxAttendees = 200,
                RegisteredAttendees = 178,
                Organizer = "Innovation Corp",
                ImageUrl = "https://via.placeholder.com/300x200?text=Product+Launch"
            },
            new Event
            {
                Id = 6,
                Name = "Charity Gala Dinner",
                Description = "An elegant evening to raise funds for local charities with fine dining and entertainment.",
                EventDate = new DateTime(2025, 4, 12, 19, 0, 0),
                Location = "Grand Ballroom, Miami, FL",
                Category = "Social",
                MaxAttendees = 300,
                RegisteredAttendees = 245,
                Organizer = "Charity Foundation",
                ImageUrl = "https://via.placeholder.com/300x200?text=Charity+Gala"
            }
        };

        /// <summary>
        /// Gets all events
        /// </summary>
        /// <returns>List of all events</returns>
        public Task<List<Event>> GetAllEventsAsync()
        {
            return Task.FromResult(_events);
        }

        /// <summary>
        /// Gets a specific event by ID
        /// </summary>
        /// <param name="id">Event ID</param>
        /// <returns>The event if found, null otherwise</returns>
        public Task<Event?> GetEventByIdAsync(int id)
        {
            var @event = _events.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(@event);
        }

        /// <summary>
        /// Gets events filtered by category
        /// </summary>
        /// <param name="category">Event category</param>
        /// <returns>List of events in the specified category</returns>
        public Task<List<Event>> GetEventsByCategoryAsync(string category)
        {
            var events = _events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            return Task.FromResult(events);
        }

        /// <summary>
        /// Gets upcoming events sorted by date
        /// </summary>
        /// <returns>List of upcoming events</returns>
        public Task<List<Event>> GetUpcomingEventsAsync()
        {
            var upcomingEvents = _events
                .Where(e => e.EventDate > DateTime.Now)
                .OrderBy(e => e.EventDate)
                .ToList();
            return Task.FromResult(upcomingEvents);
        }

        /// <summary>
        /// Registers a user for an event
        /// </summary>
        /// <param name="eventId">Event ID</param>
        /// <returns>True if registration was successful, false otherwise</returns>
        public Task<bool> RegisterForEventAsync(int eventId)
        {
            var @event = _events.FirstOrDefault(e => e.Id == eventId);
            if (@event != null && @event.RegisteredAttendees < @event.MaxAttendees)
            {
                @event.RegisteredAttendees++;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        /// <summary>
        /// Unregisters a user from an event
        /// </summary>
        /// <param name="eventId">Event ID</param>
        /// <returns>True if unregistration was successful, false otherwise</returns>
        public Task<bool> UnregisterFromEventAsync(int eventId)
        {
            var @event = _events.FirstOrDefault(e => e.Id == eventId);
            if (@event != null && @event.RegisteredAttendees > 0)
            {
                @event.RegisteredAttendees--;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        /// <summary>
        /// Generate a large list of synthetic events for performance testing
        /// </summary>
        /// <param name="count">Number of events to generate</param>
        /// <returns>List of generated events</returns>
        public Task<List<Event>> GenerateLargeEventListAsync(int count)
        {
            var list = new List<Event>(count);
            var rnd = new Random(12345);
            var categories = new[] { "Corporate", "Social", "Workshop" };

            for (int i = 1; i <= count; i++)
            {
                var cat = categories[rnd.Next(categories.Length)];
                list.Add(new Event
                {
                    Id = 1000 + i,
                    Name = $"Sample Event {i}",
                    Description = "This is a generated event for performance testing.",
                    EventDate = DateTime.Now.AddDays(rnd.Next(-365, 365)),
                    Location = $"Location {rnd.Next(1, 100)}",
                    Category = cat,
                    MaxAttendees = rnd.Next(20, 500),
                    RegisteredAttendees = rnd.Next(0, 20),
                    Organizer = "AutoGen",
                    ImageUrl = "https://via.placeholder.com/300x200?text=Sample"
                });
            }

            return Task.FromResult(list);
        }

        /// <summary>
        /// Validates an Event object using DataAnnotations
        /// </summary>
        /// <param name="event">Event to validate</param>
        /// <returns>Dictionary of property names and their validation error messages; empty if valid</returns>
        public Task<Dictionary<string, string>> ValidateEventAsync(Event @event)
        {
            var results = new Dictionary<string, string>();

            if (@event == null)
            {
                results["general"] = "Event object cannot be null";
                return Task.FromResult(results);
            }

            var context = new ValidationContext(@event);
            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(@event, context, validationResults, validateAllProperties: true))
            {
                foreach (var vr in validationResults)
                {
                    var propertyName = vr.MemberNames.FirstOrDefault() ?? "general";
                    results[propertyName] = vr.ErrorMessage ?? "Validation failed";
                }
            }

            return Task.FromResult(results);
        }
    }
}
