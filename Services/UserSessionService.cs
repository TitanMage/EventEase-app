using EventEaseApp.Models;

namespace EventEaseApp.Services;

public class UserSessionService : IUserSessionService
{
    private readonly List<Registration> _registrations = new();

    public string SessionId { get; } = Guid.NewGuid().ToString("N")[..8];

    public void AddRegistration(Registration registration)
    {
        if (!IsRegisteredForEvent(registration.EventId))
        {
            _registrations.Add(registration);
        }
    }

    public IReadOnlyList<Registration> GetRegistrations()
    {
        return _registrations.AsReadOnly();
    }

    public bool IsRegisteredForEvent(int eventId)
    {
        return _registrations.Any(r => r.EventId == eventId);
    }
}
