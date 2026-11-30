using MyJira.Domain.Entities;

namespace MyJira.Application.Interfaces;

public interface IUserRepository
{
    Task<List<AppUser>> GetAllAsync();
    Task<AppUser?> GetByIdAsync(int id);
    Task<AppUser?> GetByUsernameAsync(string username);
    Task AddAsync(AppUser user);
}
