using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventEaseApp.Models;

namespace EventEaseApp.Services
{
    public class RegistrationService
    {
        private readonly List<RegistrationModel> _registrations = new();
        private readonly AttendanceService _attendance;

        public RegistrationService(AttendanceService attendance)
        {
            _attendance = attendance;
        }

        public Task<bool> RegisterAsync(RegistrationModel reg)
        {
            _registrations.Add(reg);
            _attendance.Increment(reg.EventId);
            return Task.FromResult(true);
        }

        public IReadOnlyList<RegistrationModel> GetByEvent(Guid eventId) => _registrations.Where(r => r.EventId == eventId).ToList();
    }
}
