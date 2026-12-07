using System.Net;
using System.Net.Http.Json;

namespace MyProject.Web.Services;

/// <summary>Typed client for MyProject.WebAPI. Unwraps the response envelope and turns failures into messages.</summary>
public sealed class ApiClient(HttpClient http)
{
    public Task<ApiResult<AuthResponse>> LoginAsync(string email, string password) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "api/v1/auth/login", new { email, password });

    public Task<ApiResult<RegisterResponse>> RegisterAsync(RegisterRequest request) =>
        SendAsync<RegisterResponse>(HttpMethod.Post, "api/v1/auth/register", request);

    public Task<ApiResult<string[]>> GetUserTypesAsync() =>
        SendAsync<string[]>(HttpMethod.Get, "api/v1/auth/user-types");

    public Task<ApiResult<CurrentUser>> GetCurrentUserAsync() =>
        SendAsync<CurrentUser>(HttpMethod.Get, "api/v1/auth/me");

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string uri, object? body = null)
    {
        try
        {
            using var request = new HttpRequestMessage(method, uri);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            using var response = await http.SendAsync(request);
            var envelope = await ReadEnvelopeAsync<T>(response);

            if (response.IsSuccessStatusCode && envelope is { Success: true, Data: not null })
            {
                return ApiResult<T>.Ok(envelope.Data);
            }

            return ApiResult<T>.Fail(DescribeError(response.StatusCode, envelope));
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail(
                $"Cannot reach the API at {http.BaseAddress}. Start MyProject.WebAPI and check ApiBaseUrl in wwwroot/appsettings.json.");
        }
    }

    private static async Task<ApiEnvelope<T>?> ReadEnvelopeAsync<T>(HttpResponseMessage response)
    {
        if (response.Content.Headers.ContentType?.MediaType?.Contains("json", StringComparison.OrdinalIgnoreCase) != true)
        {
            return null;
        }

        try
        {
            return await response.Content.ReadFromJsonAsync<ApiEnvelope<T>>();
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static string DescribeError<T>(HttpStatusCode status, ApiEnvelope<T>? envelope)
    {
        var details = envelope?.Errors?.Values.SelectMany(messages => messages).ToList();
        if (details is { Count: > 0 })
        {
            return string.Join(" ", details);
        }

        return envelope?.Message ?? status switch
        {
            HttpStatusCode.Unauthorized => "Please sign in again.",
            HttpStatusCode.Forbidden => "You do not have permission to do that.",
            _ => $"The request failed ({(int)status}).",
        };
    }
}
