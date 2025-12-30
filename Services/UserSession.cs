using System;
using System.Collections.Generic;

namespace EventEaseClient.Services
{
    public class UserSession
    {
        public Guid SessionId { get; } = Guid.NewGuid();
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }

        // Attendance: eventId -> list of attendee names/emails
        public Dictionary<Guid, List<(string Name, string Email)>> Attendance { get; } = new();

        public void RegisterAttendance(Guid eventId, string name, string email)
        {
            if (!Attendance.ContainsKey(eventId))
                Attendance[eventId] = new List<(string, string)>();
            Attendance[eventId].Add((name, email));
        }
        public DateTime StartTime { get; } = DateTime.UtcNow;

        public List<string> NavigationHistory { get; } = new();
        public Dictionary<Guid, int> TicketsByEvent { get; } = new();

        public void AddPage(string page) => NavigationHistory.Add(page);

        public void RegisterTickets(Guid eventId, int count)
        {
            if (TicketsByEvent.ContainsKey(eventId))
                TicketsByEvent[eventId] += count;
            else
                TicketsByEvent[eventId] = count;
        }
    }
}
