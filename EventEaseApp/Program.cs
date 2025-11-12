using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventEaseApp;
using EventEaseApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Application services
builder.Services.AddSingleton<EventService>();
builder.Services.AddSingleton<AttendanceService>();
builder.Services.AddSingleton<RegistrationService>();
builder.Services.AddScoped<SessionState>();

await builder.Build().RunAsync();
