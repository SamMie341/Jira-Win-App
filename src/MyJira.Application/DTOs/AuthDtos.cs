namespace MyJira.Application.DTOs;

public record UserSummary(int Id, string Username, string DisplayName);

public record AuthResult(bool Success, string? Token, UserSummary? User, string? Error = null);
