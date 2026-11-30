using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MyJira.Application.DTOs;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;

namespace MyJira.Api.Services;

public class JwtAuthService(IUserRepository userRepository, IConfiguration configuration) : IAuthService
{
    public async Task<AuthResult> RegisterAsync(string username, string displayName, string password)
    {
        var normalizedUsername = username.Trim().ToLowerInvariant();
        if (normalizedUsername.Length < 3)
            return new AuthResult(false, null, null, "Username ต้องมีอย่างน้อย 3 ตัวอักษร");

        if (string.IsNullOrWhiteSpace(displayName))
            return new AuthResult(false, null, null, "กรุณากรอกชื่อแสดง (Display Name)");

        if (password.Length < 4)
            return new AuthResult(false, null, null, "Password ต้องมีอย่างน้อย 4 ตัวอักษร");

        var existing = await userRepository.GetByUsernameAsync(normalizedUsername);
        if (existing is not null)
            return new AuthResult(false, null, null, "Username นี้ถูกใช้งานแล้ว");

        var user = new AppUser
        {
            Username = normalizedUsername,
            DisplayName = displayName.Trim(),
            PasswordHash = HashPassword(password)
        };

        await userRepository.AddAsync(user);
        return BuildSuccessResult(user);
    }

    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        var normalizedUsername = username.Trim().ToLowerInvariant();
        var user = await userRepository.GetByUsernameAsync(normalizedUsername);

        if (user is null || !VerifyPassword(password, user.PasswordHash))
            return new AuthResult(false, null, null, "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");

        return BuildSuccessResult(user);
    }

    public async Task<List<UserSummary>> GetUsersAsync()
    {
        var users = await userRepository.GetAllAsync();
        return users.Select(u => new UserSummary(u.Id, u.Username, u.DisplayName)).ToList();
    }

    private AuthResult BuildSuccessResult(AppUser user)
    {
        var token = GenerateJwtToken(user);
        var summary = new UserSummary(user.Id, user.Username, user.DisplayName);
        return new AuthResult(true, token, summary);
    }

    private string GenerateJwtToken(AppUser user)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var issuer = configuration["Jwt:Issuer"] ?? "MyJira.Api";
        var audience = configuration["Jwt:Audience"] ?? "MyJira.Desktop";

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("display_name", user.DisplayName)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split(':');
        if (parts.Length != 2) return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expectedHash = Convert.FromBase64String(parts[1]);
        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
