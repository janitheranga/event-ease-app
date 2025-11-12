using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace EventEaseApp.Services
{
    // Manage a small session persisted to localStorage for continuity across reloads
    public class SessionState
    {
        private const string StorageKey = "EventEase_Session";
        private readonly IJSRuntime _js;

        public string? UserName { get; private set; }
        public string SessionId { get; private set; } = System.Guid.NewGuid().ToString();

        public SessionState(IJSRuntime js)
        {
            _js = js;
        }

        public async Task InitializeAsync()
        {
            try
            {
                var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
                if (!string.IsNullOrEmpty(json))
                {
                    var dto = JsonSerializer.Deserialize<SessionDto>(json);
                    if (dto != null)
                    {
                        UserName = dto.UserName;
                        SessionId = dto.SessionId ?? SessionId;
                    }
                }
            }
            catch
            {
                // ignore local storage errors
            }
        }

        public async Task SetUserAsync(string name)
        {
            UserName = name;
            var dto = new SessionDto { UserName = name, SessionId = SessionId };
            await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(dto));
        }

        private class SessionDto { public string? UserName { get; set; } public string? SessionId { get; set; } }
    }
}
