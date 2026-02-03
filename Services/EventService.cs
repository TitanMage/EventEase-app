using EventEaseApp.Models;

namespace EventEaseApp.Services;

public class EventService : IEventService
{
    private readonly List<Event> _events;
    private readonly List<Registration> _registrations = new();

    public EventService()
    {
        _events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Name = "Tech Innovation Summit 2026",
                Date = new DateTime(2026, 3, 15, 9, 0, 0),
                Location = "Convention Center, San Francisco",
                Description = "Join industry leaders and innovators for a day of cutting-edge technology presentations, workshops, and networking opportunities. Explore the latest in AI, cloud computing, and emerging technologies that are shaping the future.",
                ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800",
                MaxAttendees = 500,
                CurrentAttendees = 342,
                Category = "Technology"
            },
            new Event
            {
                Id = 2,
                Name = "Summer Music Festival",
                Date = new DateTime(2026, 6, 21, 14, 0, 0),
                Location = "Central Park, New York",
                Description = "Experience an unforgettable weekend of live music featuring top artists from around the world. Multiple stages, food vendors, and an electric atmosphere await you at the biggest outdoor music event of the summer.",
                ImageUrl = "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800",
                MaxAttendees = 5000,
                CurrentAttendees = 3850,
                Category = "Music"
            },
            new Event
            {
                Id = 3,
                Name = "Community Art Workshop",
                Date = new DateTime(2026, 2, 28, 10, 0, 0),
                Location = "Downtown Art Gallery, Chicago",
                Description = "Unleash your creativity in this hands-on art workshop. Learn various techniques from professional artists, experiment with different mediums, and take home your own masterpiece. All skill levels welcome!",
                ImageUrl = "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800",
                MaxAttendees = 30,
                CurrentAttendees = 18,
                Category = "Arts"
            },
            new Event
            {
                Id = 4,
                Name = "Startup Pitch Competition",
                Date = new DateTime(2026, 4, 10, 13, 0, 0),
                Location = "Innovation Hub, Austin",
                Description = "Watch promising startups pitch their innovative ideas to a panel of venture capitalists and industry experts. Network with entrepreneurs, investors, and fellow tech enthusiasts in this high-energy competition.",
                ImageUrl = "https://images.unsplash.com/photo-1559136555-9303baea8ebd?w=800",
                MaxAttendees = 200,
                CurrentAttendees = 156,
                Category = "Business"
            },
            new Event
            {
                Id = 5,
                Name = "Wellness & Yoga Retreat",
                Date = new DateTime(2026, 5, 5, 7, 0, 0),
                Location = "Serenity Resort, Sedona",
                Description = "Rejuvenate your mind, body, and soul in this immersive wellness retreat. Enjoy guided meditation sessions, yoga classes, healthy cuisine, and breathtaking natural surroundings for a truly transformative experience.",
                ImageUrl = "https://images.unsplash.com/photo-1545205597-3d9d02c29597?w=800",
                MaxAttendees = 50,
                CurrentAttendees = 38,
                Category = "Wellness"
            },
            new Event
            {
                Id = 6,
                Name = "Food & Wine Festival",
                Date = new DateTime(2026, 7, 12, 16, 0, 0),
                Location = "Waterfront Plaza, Miami",
                Description = "Indulge in culinary excellence at this premier food and wine festival. Sample dishes from award-winning chefs, discover new wines from renowned vineyards, and enjoy live entertainment as the sun sets over the water.",
                ImageUrl = "https://images.unsplash.com/photo-1510812431401-41d2bd2722f3?w=800",
                MaxAttendees = 1000,
                CurrentAttendees = 720,
                Category = "Food"
            }
        };
    }

    public Task<List<Event>> GetAllEventsAsync()
    {
        return Task.FromResult(_events);
    }

    public Task<Event?> GetEventByIdAsync(int id)
    {
        var eventItem = _events.FirstOrDefault(e => e.Id == id);
        return Task.FromResult(eventItem);
    }

    public Task<bool> RegisterForEventAsync(Registration registration)
    {
        var eventItem = _events.FirstOrDefault(e => e.Id == registration.EventId);
        if (eventItem == null || eventItem.CurrentAttendees >= eventItem.MaxAttendees)
        {
            return Task.FromResult(false);
        }

        registration.Id = _registrations.Count + 1;
        registration.RegistrationDate = DateTime.Now;
        _registrations.Add(registration);
        eventItem.CurrentAttendees++;

        return Task.FromResult(true);
    }
}
