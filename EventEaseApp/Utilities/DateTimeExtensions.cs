using System;

namespace EventEaseApp.Utilities
{
    public static class DateTimeExtensions
    {
        public static string ToFriendlyString(this DateTime dt)
        {
            // Example: "Wednesday, Nov 12, 2025 3:45 PM"
            return dt.ToString("dddd, MMM d, yyyy h:mm tt");
        }
    }
}
