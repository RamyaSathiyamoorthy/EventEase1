using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EventEaseClient.Models;

namespace EventEaseClient.Services
{
    public interface IEventService
    {
        Task<EventModel?> GetEventByIdAsync(Guid id);
        Task<List<EventModel>> GetEventsAsync();
        Task RegisterForEventAsync(Guid id, int tickets);
    }
}
