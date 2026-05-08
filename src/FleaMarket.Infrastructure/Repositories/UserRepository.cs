using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using FleaMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FleaMarket.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly FleaMarketDbContext _db;

    public UserRepository(FleaMarketDbContext db) => _db = db;

    public async Task<User?> GetByIdAsync(Guid id) =>
        await _db.Users.FindAsync(id);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByUserNameAsync(string userName) =>
        await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName);

    public async Task<User> AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        _db.Users.Update(user);
        await _db.SaveChangesAsync();
    }
}
