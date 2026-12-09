using BlushSalon.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlushSalon.Components;

public abstract class ApiPage : ComponentBase
{
    [Inject] protected SalonClient Api { get; set; } = null!;
    protected string Error { get; set; } = "";
    protected bool Busy { get; private set; }
    protected abstract Task Load();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await Run(Load);
            StateHasChanged();
        }
    }

    protected async Task Run(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        Error = "";
        try { await action(); }
        catch (JSException ex) { Error = ex.Message.Split('\n')[0]; }
        finally { Busy = false; }
    }
}
