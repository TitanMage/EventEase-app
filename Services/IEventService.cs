using EventEaseApp.Models;

namespace EventEaseApp.Services;

public interface IEventService
{
    Task<List<Event>> GetAllEventsAsync();
    Task<Event?> GetEventByIdAsync(int id);
    Task<bool> RegisterForEventAsync(Registration registration);
}
