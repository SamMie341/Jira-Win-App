using System.Net.Http;
using System.Net.Http.Json;
using MyJira.Application.DTOs;
using MyJira.Application.Interfaces;

namespace MyJira.Desktop.Services;

public class ApiAuthService(HttpClient http, SessionService session) : IAuthService
{
    private record RegisterPayload(string Username, string DisplayName, string Password);
    private record LoginPayload(string Username, string Password);

    public async Task<AuthResult> RegisterAsync(string username, string displayName, string password)
    {
        var response = await http.PostAsJsonAsync("api/auth/register", new RegisterPayload(username, displayName, password));
        var result = await response.Content.ReadFromJsonAsync<AuthResult>()
            ?? new AuthResult(false, null, null, "ไม่ได้รับข้อมูลตอบกลับจากเซิร์ฟเวอร์");

        if (result.Success && result.Token is not null && result.User is not null)
            session.SetSession(result.Token, result.User);

        return result;
    }

    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        var response = await http.PostAsJsonAsync("api/auth/login", new LoginPayload(username, password));
        var result = await response.Content.ReadFromJsonAsync<AuthResult>()
            ?? new AuthResult(false, null, null, "ไม่ได้รับข้อมูลตอบกลับจากเซิร์ฟเวอร์");

        if (result.Success && result.Token is not null && result.User is not null)
            session.SetSession(result.Token, result.User);

        return result;
    }

    public async Task<List<UserSummary>> GetUsersAsync()
        => await http.GetFromJsonAsync<List<UserSummary>>("api/users") ?? [];
}
