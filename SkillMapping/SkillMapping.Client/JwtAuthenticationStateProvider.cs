using SkillMapping.Shared.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Newtonsoft.Json.Linq;
using System.Security.Claims;
using System.Text.Json;

public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IJSRuntime _js;
    private readonly NavigationManager _navigationManager;
    public JwtAuthenticationStateProvider(IJSRuntime js, NavigationManager navigationManager)
    {
        _js = js;
        _navigationManager = navigationManager;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await GetAccessTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        var claims = ParseClaimsFromJwt(token);
        var identity = new ClaimsIdentity(claims, "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }
    public async Task AuthorizeOrRedirectAsync(UserRole[] allowedRoles, string? forbiddenPage = "/forbidden", string? loginPage = "/login")
    {
        var token = await GetAccessTokenAsync();

        if (string.IsNullOrEmpty(token))
        {
            _navigationManager.NavigateTo(loginPage ?? "/login", true);
            return;
        }

        try
        {
            var claims = ParseClaimsFromJwt(token).ToList();
            var userRole = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userRole) ||
                !allowedRoles.Any(r => r.ToString().Equals(userRole, StringComparison.OrdinalIgnoreCase)))
            {
                _navigationManager.NavigateTo($"/Error?message={Uri.EscapeDataString("You do not have permission")}", true);

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"JWT decode failed: {ex.Message}");
            _navigationManager.NavigateTo(loginPage ?? "/login", true);
        }
    }
    public async Task MarkUserAsAuthenticated(string token)
    {

        var claims = ParseClaimsFromJwt(token);
        var identity = new ClaimsIdentity(claims, "jwt");
        var user = new ClaimsPrincipal(identity);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarkUserAsLoggedOut()
    {
        await _js.InvokeVoidAsync("sessionStorage.removeItem", "accessToken");
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()))));
    }

    private async Task<string?> GetAccessTokenAsync()
    {
        try
        {
            return await _js.InvokeAsync<string>("sessionStorage.getItem", "accessToken");
        }
        catch (JSException ex)
        {
            Console.WriteLine($"JS interop error while reading token: {ex.Message}");
            return null;
        }
    }

    private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

        var claims = new List<Claim>();
        if (keyValuePairs != null)
        {
            foreach (var kvp in keyValuePairs)
            {
                if (kvp.Key.Equals("role", StringComparison.OrdinalIgnoreCase))
                {
                    if (kvp.Value is JsonElement el && el.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var r in el.EnumerateArray())
                            claims.Add(new Claim(ClaimTypes.Role, r.GetString() ?? ""));
                    }
                    else
                    {
                        claims.Add(new Claim(ClaimTypes.Role, kvp.Value?.ToString() ?? ""));
                    }
                }
                else
                {
                    claims.Add(new Claim(kvp.Key, kvp.Value?.ToString() ?? ""));
                }
            }
        }
        return claims;
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64.Replace('-', '+').Replace('_', '/'));
    }
}
