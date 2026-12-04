using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using MyJira.Application.DTOs;

namespace MyJira.Desktop.Services;

public class SessionService(HttpClient http)
{
    private static readonly byte[] Entropy = "MyJira-DPAPI-Salt-2026"u8.ToArray();
    private static string SessionFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MyJira", "session.dat");

    private record StoredSession(string Token, UserSummary User);

    public UserSummary? CurrentUser { get; private set; }
    public string? Token { get; private set; }

    public void SaveSession()
    {
        if (string.IsNullOrEmpty(Token) || CurrentUser is null) return;
        Directory.CreateDirectory(Path.GetDirectoryName(SessionFilePath)!);
        var json = JsonSerializer.SerializeToUtf8Bytes(new StoredSession(Token, CurrentUser));
        var encrypted = ProtectedData.Protect(json, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(SessionFilePath, encrypted);
    }

    public bool TryRestoreSession()
    {
        try
        {
            if (!File.Exists(SessionFilePath)) return false;
            var encrypted = File.ReadAllBytes(SessionFilePath);
            var json = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
            var saved = JsonSerializer.Deserialize<StoredSession>(json);
            if(saved is null || IsTokenExpired(saved.Token))
            {
                ClearSavedFile();
                return false;
            }
            SetSession(saved.Token, saved.User);
            return true;
        }
        catch
        {
            ClearSavedFile();
            return false;
        }
    }

    public void ClearSavedFile()
    {
        if (File.Exists(SessionFilePath)) File.Delete(SessionFilePath);
    }

    private static bool IsTokenExpired(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3) return true;
        var payload = parts[1].PadRight(parts[1].Length + (4 - parts[1].Length % 4) % 4, '=').Replace('-', '+').Replace('_', '/');
        using var doc = JsonDocument.Parse(Convert.FromBase64String(payload));
        return !doc.RootElement.TryGetProperty("exp", out var exp) || DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()) <= DateTimeOffset.UtcNow.AddMinutes(5);
    }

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
        ClearSavedFile();
    }
}
