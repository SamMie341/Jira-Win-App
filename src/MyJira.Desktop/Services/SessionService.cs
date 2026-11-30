using System.Net.Http;
using System.Net.Http.Headers;
using MyJira.Application.DTOs;

namespace MyJira.Desktop.Services;

public class SessionService(HttpClient http)
{
    public UserSummary? CurrentUser { get; private set; }
    public string? Token { get; private set; }

    public void SetSession(string token, UserSummary user)
    {
        Token = token;
        CurrentUser = user;
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public void ClearSession()
    {
        Token = null;
        CurrentUser = null;
        http.DefaultRequestHeaders.Authorization = null;
    }
}
