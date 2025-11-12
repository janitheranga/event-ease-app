# EventEase

EventEase is a sample Blazor WebAssembly application demonstrating a small event management UI: browsing events, viewing details, registering for events, session persistence, and attendance tracking.

This repository contains a lightweight client-only demo (in-memory services). It is intended as a starting point for a full event management application.

## Key features

- Browse long lists of events using virtualization for performance.
- Event details with editable `EventCard` component (two-way binding and validation).
- Registration form with DataAnnotations validation (name + email).
- Modal registration UX (usable from event details) and standalone registration page.
- Simple session persistence using browser `localStorage` (via `SessionState`).
- Attendance tracking (in-memory `AttendanceService`) and registrations stored in-memory.
- Graceful routing and NotFound page handling.

## Project layout

- `EventEaseApp/` — Blazor WebAssembly project
  - `Pages/` — pages (EventsList, EventDetails, Registration, Attendance, NotFound)
  - `Shared/` — shared components (`EventCard`, `Modal`, `RegistrationForm`)
  - `Services/` — in-memory services (`EventService`, `RegistrationService`, `AttendanceService`, `SessionState`)
  - `Models/` — `EventModel`, `RegistrationModel`
  - `Utilities/` — small helpers (e.g., `DateTimeExtensions`)
  - `wwwroot/` — static assets (Bootstrap CSS, app CSS)

## Prerequisites

- .NET SDK 10.0 (preview used in the project). The project currently targets `net10.0`.
- A modern browser to run the Blazor WebAssembly app.

Note: If you get SDK compatibility warnings, install the version that matches the SDK used in `EventEaseApp.csproj` or retarget the project to an installed SDK.

## Quick test

- Open `/events` to browse the virtualized event list. There are seeded events (for performance checking).
- Click an event's Details to view and edit event fields using the `EventCard` (validation prevents invalid saves).
- From Details click Register to open the modal registration UX. Submit valid name and email to register.
- After registration you will be navigated to the attendance summary for the event.
- Test routing by opening a non-existent path to verify NotFound page renders inside the layout.

## Notes

- Data is currently in-memory and non-persistent; services are singletons to simplify the demo.
- `SessionState` persists a small session object to `localStorage` for username continuity across reloads.
- The app uses Bootstrap CSS and Bootstrap Icons (via CDN). The modal component is implemented without JS (CSS-based visibility toggling). If you prefer native Bootstrap JS modals, you can remove the lightweight modal and wire Bootstrap's modal handlers.

## Troubleshooting

- Build errors complaining about .NET SDK version: install the SDK that matches `TargetFramework` (or change the target to a supported SDK in the `.csproj`).
- If icons don't appear, ensure the Bootstrap Icons CDN is reachable or replace the CDN link with a local icon set.
