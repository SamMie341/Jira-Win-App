using MyJira.Application.DTOs;

namespace MyJira.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string username, string displayName, string password);
    Task<AuthResult> LoginAsync(string username, string password);
    Task<List<UserSummary>> GetUsersAsync();
}
