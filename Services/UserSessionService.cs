using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventEase.Services
{
    /// <summary>
    /// Service for managing user session state and tracking user activity
    /// </summary>
    public class UserSessionService
    {
        /// <summary>
        /// Unique session identifier
        /// </summary>
        public string SessionId { get; private set; }

        /// <summary>
        /// Current logged-in user identifier (can be expanded for authentication)
        /// </summary>
        public string? CurrentUserId { get; private set; }

        /// <summary>
        /// Current user's display name
        /// </summary>
        public string? CurrentUserName { get; private set; }

        /// <summary>
        /// User's email address
        /// </summary>
        public string? CurrentUserEmail { get; private set; }

        /// <summary>
        /// Timestamp when session was created
        /// </summary>
        public DateTime SessionStartTime { get; private set; }

        /// <summary>
        /// Track events the user has registered for (event IDs)
        /// </summary>
        private readonly HashSet<int> _registeredEventIds = new();

        /// <summary>
        /// Track user's attendance at events
        /// </summary>
        private readonly Dictionary<int, AttendanceRecord> _attendanceRecords = new();

        public UserSessionService()
        {
            // Generate a unique session ID for this user session
            SessionId = Guid.NewGuid().ToString("N")[..16];
            SessionStartTime = DateTime.UtcNow;
            
            // For demo purposes, initialize with a default user
            InitializeDefaultUser();
        }

        /// <summary>
        /// Initialize a default user for demo/testing purposes
        /// </summary>
        private void InitializeDefaultUser()
        {
            CurrentUserId = Guid.NewGuid().ToString("N")[..8];
            CurrentUserName = "Guest User";
            CurrentUserEmail = "guest@eventease.local";
        }

        /// <summary>
        /// Login user with provided credentials (simplified for demo)
        /// </summary>
        public Task<bool> LoginAsync(string userId, string userName, string email)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
                return Task.FromResult(false);

            CurrentUserId = userId;
            CurrentUserName = userName;
            CurrentUserEmail = email;
            
            return Task.FromResult(true);
        }

        /// <summary>
        /// Logout current user and clear session
        /// </summary>
        public Task<bool> LogoutAsync()
        {
            CurrentUserId = null;
            CurrentUserName = null;
            CurrentUserEmail = null;
            _registeredEventIds.Clear();
            _attendanceRecords.Clear();

            return Task.FromResult(true);
        }

        /// <summary>
        /// Record that user registered for an event
        /// </summary>
        public Task<bool> RegisterForEventAsync(int eventId)
        {
            if (eventId <= 0)
                return Task.FromResult(false);

            _registeredEventIds.Add(eventId);
            
            // Auto-create attendance record
            if (!_attendanceRecords.ContainsKey(eventId))
            {
                _attendanceRecords[eventId] = new AttendanceRecord
                {
                    EventId = eventId,
                    UserId = CurrentUserId!,
                    RegisteredAt = DateTime.UtcNow,
                    Status = AttendanceStatus.Registered
                };
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// Unregister user from an event
        /// </summary>
        public Task<bool> UnregisterFromEventAsync(int eventId)
        {
            if (eventId <= 0)
                return Task.FromResult(false);

            _registeredEventIds.Remove(eventId);
            
            if (_attendanceRecords.ContainsKey(eventId))
            {
                _attendanceRecords[eventId].Status = AttendanceStatus.Unregistered;
                _attendanceRecords[eventId].UnregisteredAt = DateTime.UtcNow;
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// Check if user is registered for a specific event
        /// </summary>
        public Task<bool> IsRegisteredForEventAsync(int eventId)
        {
            return Task.FromResult(_registeredEventIds.Contains(eventId));
        }

        /// <summary>
        /// Get all events user is registered for
        /// </summary>
        public Task<List<int>> GetRegisteredEventsAsync()
        {
            return Task.FromResult(_registeredEventIds.ToList());
        }

        /// <summary>
        /// Mark user as attended an event
        /// </summary>
        public Task<bool> MarkAttendedAsync(int eventId)
        {
            if (!_attendanceRecords.ContainsKey(eventId))
                return Task.FromResult(false);

            _attendanceRecords[eventId].Status = AttendanceStatus.Attended;
            _attendanceRecords[eventId].AttendedAt = DateTime.UtcNow;

            return Task.FromResult(true);
        }

        /// <summary>
        /// Get attendance record for a specific event
        /// </summary>
        public Task<AttendanceRecord?> GetAttendanceRecordAsync(int eventId)
        {
            var found = _attendanceRecords.TryGetValue(eventId, out var record);
            return Task.FromResult(found ? record : null);
        }

        /// <summary>
        /// Get all attendance records for the user
        /// </summary>
        public Task<List<AttendanceRecord>> GetAttendanceHistoryAsync()
        {
            return Task.FromResult(_attendanceRecords.Values.ToList());
        }

        /// <summary>
        /// Get session duration in minutes
        /// </summary>
        public int GetSessionDurationMinutes()
        {
            return (int)(DateTime.UtcNow - SessionStartTime).TotalMinutes;
        }

        /// <summary>
        /// Check if user has an active session
        /// </summary>
        public bool HasActiveSession => !string.IsNullOrEmpty(CurrentUserId);
    }

    /// <summary>
    /// Represents a user's attendance record for a specific event
    /// </summary>
    public class AttendanceRecord
    {
        public int EventId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime? AttendedAt { get; set; }
        public DateTime? UnregisteredAt { get; set; }
    }

    /// <summary>
    /// Enumeration of attendance statuses
    /// </summary>
    public enum AttendanceStatus
    {
        Registered = 0,
        Attended = 1,
        Unregistered = 2,
        Cancelled = 3
    }
}
