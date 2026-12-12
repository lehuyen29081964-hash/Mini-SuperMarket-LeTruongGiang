using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClientService
{
    public static async Task LoginAsync(string username, string password)
    {
        using var response = await ApiClient.Client.PostAsJsonAsync("auth/login", new LoginRequest(username, password));
        await ApiClient.EnsureSuccessAsync(response);

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>()
            ?? throw new JsonException("API không trả về thông tin đăng nhập.");
        var role = GetRoleFromToken(loginResponse.AccessToken);
        SessionManager.StartSession(loginResponse.AccessToken, role);
    }

    public static HttpClient GetAuthenticatedClient()
    {
        if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
        {
            throw new InvalidOperationException("Chưa có phiên đăng nhập hợp lệ.");
        }

        ApiClient.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return ApiClient.Client;
    }

    private static string GetRoleFromToken(string token)
    {
        var segments = token.Split('.');
        if (segments.Length != 3)
        {
            throw new JsonException("JWT token API trả về không hợp lệ.");
        }

        var payload = segments[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using var document = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));

        if (TryGetRole(document.RootElement, "role", out var role)
            || TryGetRole(document.RootElement, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", out role))
        {
            return role;
        }

        throw new JsonException("JWT token không chứa role hợp lệ.");
    }

    private static bool TryGetRole(JsonElement payload, string claimName, out string role)
    {
        if (payload.TryGetProperty(claimName, out var roleClaim)
            && roleClaim.ValueKind == JsonValueKind.String
            && !string.IsNullOrWhiteSpace(roleClaim.GetString()))
        {
            role = roleClaim.GetString()!;
            return true;
        }

        role = string.Empty;
        return false;
    }

    private sealed record LoginRequest(string Username, string Password);
    private sealed record LoginResponse(string AccessToken);
}
