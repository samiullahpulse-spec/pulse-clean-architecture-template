using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace MyProject.Web.Auth;

/// <summary>
/// Builds the signed-in user from the stored JWT so the UI can show names and roles
/// (<c>&lt;AuthorizeView Roles="QC"&gt;</c>). The browser only reads the token; the API validates it.
/// </summary>
public sealed class JwtAuthenticationStateProvider(TokenStore tokens) : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await tokens.GetAsync();
        var identity = CreateIdentity(token);

        if (identity is null)
        {
            if (token is not null)
            {
                await tokens.ClearAsync(); // expired or malformed
            }

            return Anonymous;
        }

        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public async Task SignInAsync(string accessToken)
    {
        await tokens.SetAsync(accessToken);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task SignOutAsync()
    {
        await tokens.ClearAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static ClaimsIdentity? CreateIdentity(string? token)
    {
        var parts = token?.Split('.');
        if (parts is not { Length: 3 })
        {
            return null;
        }

        try
        {
            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + ((4 - (payload.Length % 4)) % 4), '=');

            using var json = JsonDocument.Parse(Convert.FromBase64String(payload));
            var claims = new List<Claim>();
            foreach (var property in json.RootElement.EnumerateObject())
            {
                if (property.Value.ValueKind == JsonValueKind.Array)
                {
                    claims.AddRange(property.Value.EnumerateArray().Select(value => new Claim(property.Name, value.ToString())));
                }
                else
                {
                    claims.Add(new Claim(property.Name, property.Value.ToString()));
                }
            }

            var expires = claims.Find(claim => claim.Type == "exp");
            if (expires is null
                || !long.TryParse(expires.Value, out var seconds)
                || DateTimeOffset.FromUnixTimeSeconds(seconds) <= DateTimeOffset.UtcNow)
            {
                return null;
            }

            // Same claim names the API issues: "name" and "role".
            return new ClaimsIdentity(claims, authenticationType: "jwt", nameType: "name", roleType: "role");
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
