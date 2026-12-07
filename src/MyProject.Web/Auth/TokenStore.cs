using Microsoft.JSInterop;

namespace MyProject.Web.Auth;

/// <summary>
/// Keeps the access token in the browser's localStorage so a page reload keeps the user signed in.
/// </summary>
/// <remarks>
/// localStorage is readable by any script on the page: keep third-party scripts out and the token
/// lifetime short (Jwt:AccessTokenLifetimeMinutes on the API).
/// </remarks>
public sealed class TokenStore(IJSRuntime js)
{
    private const string StorageKey = "auth.accessToken";

    private string? _token;
    private bool _loaded;

    public async ValueTask<string?> GetAsync()
    {
        if (!_loaded)
        {
            _token = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            _loaded = true;
        }

        return _token;
    }

    public async ValueTask SetAsync(string token)
    {
        _token = token;
        _loaded = true;
        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, token);
    }

    public async ValueTask ClearAsync()
    {
        _token = null;
        _loaded = true;
        await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
    }
}
