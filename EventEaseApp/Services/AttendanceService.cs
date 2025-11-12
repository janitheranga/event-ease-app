using System;
using System.Collections.Concurrent;

namespace EventEaseApp.Services
{
    // Track attendance counts per event in-memory (thread-safe)
    public class AttendanceService
    {
        private readonly ConcurrentDictionary<Guid, int> _counts = new();

        public int GetCount(Guid eventId) => _counts.TryGetValue(eventId, out var c) ? c : 0;

        public int Increment(Guid eventId)
        {
            return _counts.AddOrUpdate(eventId, 1, (_, old) => old + 1);
        }
    }
}
