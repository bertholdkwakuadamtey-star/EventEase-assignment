using EventEase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventEase.Services
{
    /// <summary>
    /// Service for tracking and monitoring event attendance and participation
    /// </summary>
    public class AttendanceTrackerService
    {
        /// <summary>
        /// Store attendance data per event
        /// </summary>
        private readonly Dictionary<int, EventAttendanceData> _eventAttendance = new();

        /// <summary>
        /// Record attendance for a user at an event
        /// </summary>
        public Task<bool> RecordAttendanceAsync(int eventId, string userId, AttendanceAction action)
        {
            if (eventId <= 0 || string.IsNullOrWhiteSpace(userId))
                return Task.FromResult(false);

            if (!_eventAttendance.ContainsKey(eventId))
            {
                _eventAttendance[eventId] = new EventAttendanceData { EventId = eventId };
            }

            var attendanceData = _eventAttendance[eventId];

            switch (action)
            {
                case AttendanceAction.CheckIn:
                    attendanceData.CheckedInUsers.Add(userId);
                    attendanceData.CheckInTimes[userId] = DateTime.UtcNow;
                    break;

                case AttendanceAction.CheckOut:
                    attendanceData.CheckedOutUsers.Add(userId);
                    if (attendanceData.CheckInTimes.TryGetValue(userId, out var checkInTime))
                    {
                        attendanceData.DurationMinutes[userId] = 
                            (int)(DateTime.UtcNow - checkInTime).TotalMinutes;
                    }
                    break;

                case AttendanceAction.NoShow:
                    attendanceData.NoShowUsers.Add(userId);
                    break;

                case AttendanceAction.Cancelled:
                    attendanceData.CancelledUsers.Add(userId);
                    break;
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// Get attendance summary for a specific event
        /// </summary>
        public Task<EventAttendanceData?> GetEventAttendanceSummaryAsync(int eventId)
        {
            var found = _eventAttendance.TryGetValue(eventId, out var data);
            return Task.FromResult(found ? data : null);
        }

        /// <summary>
        /// Get user's attendance record for an event
        /// </summary>
        public Task<UserEventAttendance?> GetUserAttendanceAsync(int eventId, string userId)
        {
            if (!_eventAttendance.TryGetValue(eventId, out var eventData))
                return Task.FromResult<UserEventAttendance?>(null);

            var record = new UserEventAttendance
            {
                EventId = eventId,
                UserId = userId,
                IsCheckedIn = eventData.CheckedInUsers.Contains(userId),
                IsCheckedOut = eventData.CheckedOutUsers.Contains(userId),
                IsNoShow = eventData.NoShowUsers.Contains(userId),
                IsCancelled = eventData.CancelledUsers.Contains(userId)
            };

            if (eventData.CheckInTimes.TryGetValue(userId, out var checkInTime))
                record.CheckInTime = checkInTime;

            if (eventData.DurationMinutes.TryGetValue(userId, out var duration))
                record.AttendanceDurationMinutes = duration;

            return Task.FromResult<UserEventAttendance?>(record);
        }

        /// <summary>
        /// Get attendance statistics for an event
        /// </summary>
        public Task<AttendanceStatistics> GetAttendanceStatsAsync(int eventId)
        {
            var stats = new AttendanceStatistics { EventId = eventId };

            if (_eventAttendance.TryGetValue(eventId, out var eventData))
            {
                stats.RegisteredCount = eventData.CheckedInUsers.Count + 
                                       eventData.CheckedOutUsers.Count + 
                                       eventData.NoShowUsers.Count + 
                                       eventData.CancelledUsers.Count;
                stats.CheckedInCount = eventData.CheckedInUsers.Count;
                stats.CheckedOutCount = eventData.CheckedOutUsers.Count;
                stats.NoShowCount = eventData.NoShowUsers.Count;
                stats.CancelledCount = eventData.CancelledUsers.Count;
                stats.AttendanceRate = stats.RegisteredCount > 0 
                    ? (stats.CheckedInCount / (double)stats.RegisteredCount) * 100 
                    : 0;
            }

            return Task.FromResult(stats);
        }

        /// <summary>
        /// Get all events with attendance data
        /// </summary>
        public Task<List<EventAttendanceData>> GetAllEventAttendanceAsync()
        {
            return Task.FromResult(_eventAttendance.Values.ToList());
        }

        /// <summary>
        /// Clear attendance data for an event (for testing/reset)
        /// </summary>
        public Task<bool> ClearEventAttendanceAsync(int eventId)
        {
            return Task.FromResult(_eventAttendance.Remove(eventId));
        }
    }

    /// <summary>
    /// Attendance data for a specific event
    /// </summary>
    public class EventAttendanceData
    {
        public int EventId { get; set; }
        public HashSet<string> CheckedInUsers { get; set; } = new();
        public HashSet<string> CheckedOutUsers { get; set; } = new();
        public HashSet<string> NoShowUsers { get; set; } = new();
        public HashSet<string> CancelledUsers { get; set; } = new();
        public Dictionary<string, DateTime> CheckInTimes { get; set; } = new();
        public Dictionary<string, int> DurationMinutes { get; set; } = new();
    }

    /// <summary>
    /// User's attendance for a specific event
    /// </summary>
    public class UserEventAttendance
    {
        public int EventId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsCheckedIn { get; set; }
        public bool IsCheckedOut { get; set; }
        public bool IsNoShow { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime? CheckInTime { get; set; }
        public int AttendanceDurationMinutes { get; set; }
    }

    /// <summary>
    /// Attendance statistics for an event
    /// </summary>
    public class AttendanceStatistics
    {
        public int EventId { get; set; }
        public int RegisteredCount { get; set; }
        public int CheckedInCount { get; set; }
        public int CheckedOutCount { get; set; }
        public int NoShowCount { get; set; }
        public int CancelledCount { get; set; }
        public double AttendanceRate { get; set; }
    }

    /// <summary>
    /// Attendance action enumeration
    /// </summary>
    public enum AttendanceAction
    {
        CheckIn = 0,
        CheckOut = 1,
        NoShow = 2,
        Cancelled = 3
    }
}
