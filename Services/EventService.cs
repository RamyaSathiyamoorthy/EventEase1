using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventEaseClient.Models;

namespace EventEaseClient.Services
{
    public class EventService : IEventService
    {
        private static readonly List<EventModel> _events = new()
        {
            new EventModel
            {
                Id = Guid.NewGuid(),
                Name = "Tech Conference",
                // Fixed UTC date for reliability
                Date = new DateTime(2026, 1, 8, 11, 0, 0, DateTimeKind.Utc),
                Location = "Chennai",
                Description = "A conference about the latest in tech.",
                Price = 500,
                Capacity = 100,
                RegisteredCount = 20
            },
            new EventModel
            {
                Id = Guid.NewGuid(),
                Name = "Music Festival",
                // Fixed UTC date for reliability
                Date = new DateTime(2026, 2, 15, 18, 30, 0, DateTimeKind.Utc),
                Location = "Salem",
                Description = "Enjoy live music performances.",
                Price = 1000,
                Capacity = 200,
                RegisteredCount = 50
            }
        };

        public Task<EventModel?> GetEventByIdAsync(Guid id)
        {
            var evt = _events.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(evt);
        }

        public Task<List<EventModel>> GetEventsAsync()
        {
            return Task.FromResult(_events);
        }
        public Task RegisterForEventAsync(Guid id, int tickets)
         { 
            
            var evt = _events.FirstOrDefault(e => e.Id == id); 
            if (evt != null) 
            { 
                evt.RegisteredCount += tickets; 
            }
             return Task.CompletedTask;
              }
    }
}
