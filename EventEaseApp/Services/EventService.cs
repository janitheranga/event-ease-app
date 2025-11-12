using System;
using System.Collections.Generic;
using System.Linq;
using EventEaseApp.Models;

namespace EventEaseApp.Services
{
    // Simple in-memory event store. Singleton for demo purposes.
    public class EventService
    {
        private readonly List<EventModel> _events = new();

        public EventService()
        {
            // Seed a fair number of events to demonstrate virtualization/performance
            for (int i = 1; i <= 1000; i++)
            {
                _events.Add(new EventModel
                {
                    Name = $"Event {i}",
                    Date = DateTime.Now.AddDays(i),
                    Location = $"Location {i}",
                    Attendees = 0
                });
            }
        }

        public IReadOnlyList<EventModel> GetAll() => _events;

        public EventModel? Get(Guid id) => _events.FirstOrDefault(e => e.Id == id);

        public void Add(EventModel ev) => _events.Add(ev);

        public void Update(EventModel ev)
        {
            var existing = _events.FirstOrDefault(e => e.Id == ev.Id);
            if (existing != null)
            {
                existing.Name = ev.Name;
                existing.Date = ev.Date;
                existing.Location = ev.Location;
            }
        }
    }
}
