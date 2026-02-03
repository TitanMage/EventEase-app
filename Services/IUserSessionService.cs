using EventEaseApp.Models;

namespace EventEaseApp.Services;

public interface IUserSessionService
{
    string SessionId { get; }
    void AddRegistration(Registration registration);
    IReadOnlyList<Registration> GetRegistrations();
    bool IsRegisteredForEvent(int eventId);
}
