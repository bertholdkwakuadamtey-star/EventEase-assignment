using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    /// <summary>
    /// Represents an event in the EventEase application
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Unique identifier for the event
        /// </summary>
        public int Id { get; set; }

    /// <summary>
    /// Name of the event
    /// </summary>
    [Required(ErrorMessage = "Event name is required")]
    [StringLength(200, ErrorMessage = "Event name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the event
    /// </summary>
    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Event start date and time
        /// </summary>
        public DateTime EventDate { get; set; }

    /// <summary>
    /// Location/address of the event
    /// </summary>
    [Required(ErrorMessage = "Location is required")]
    [StringLength(300, ErrorMessage = "Location cannot exceed 300 characters")]
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Category of the event (Corporate, Social, Workshop, etc.)
    /// </summary>
    [Required(ErrorMessage = "Category is required")]
    [StringLength(100, ErrorMessage = "Category cannot exceed 100 characters")]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Maximum number of attendees
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "MaxAttendees must be zero or greater")]
    public int MaxAttendees { get; set; }

    /// <summary>
    /// Current number of registered attendees
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "RegisteredAttendees must be zero or greater")]
    public int RegisteredAttendees { get; set; }

    /// <summary>
    /// Organizer name
    /// </summary>
    [Required(ErrorMessage = "Organizer is required")]
    [StringLength(200, ErrorMessage = "Organizer cannot exceed 200 characters")]
    public string Organizer { get; set; } = string.Empty;

        /// <summary>
        /// Event image URL
        /// </summary>
        [Url(ErrorMessage = "ImageUrl must be a valid URL")]
        [DataType(DataType.ImageUrl)]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
