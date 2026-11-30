using Microsoft.EntityFrameworkCore;
using MyJira.Application.Interfaces;
using MyJira.Domain.Entities;
using MyJira.Infrastructure.Persistence;

namespace MyJira.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<List<AppUser>> GetAllAsync()
        => db.Users.OrderBy(u => u.DisplayName).ToListAsync();

    public Task<AppUser?> GetByIdAsync(int id)
        => db.Users.FirstOrDefaultAsync(u => u.Id == id);

    public Task<AppUser?> GetByUsernameAsync(string username)
        => db.Users.FirstOrDefaultAsync(u => u.Username == username);

    public async Task AddAsync(AppUser user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
