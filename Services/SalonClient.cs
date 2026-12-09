using Microsoft.JSInterop;

namespace BlushSalon.Services;

public class SalonClient(IJSRuntime js)
{
    public ValueTask<T> Get<T>(string path) => js.InvokeAsync<T>("salon.request", path, "GET", null);
    public ValueTask Write(string path, string method, object? body = null) =>
        js.InvokeVoidAsync("salon.request", path, method, body);
}
