using Clinics.Identity.Application.Auth.Interfaces;
using Clinics.Identity.Domain.Entities;
using Clinics.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Identity.Infrastructure.Repositories;

public class UserRepository(IdentityDbContext context) : IUserRepository
{
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct)
    {
        return context.Users.AnyAsync(u => u.Email == email, ct);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    {
        return context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public void Add(User user)
    {
        context.Users.Add(user);
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        return context.SaveChangesAsync(ct);
    }
}