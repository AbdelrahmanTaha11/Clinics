using Clinics.Identity.Domain.Entities;

namespace Clinics.Identity.Application.Auth.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    void Add(User user);
    Task SaveChangesAsync(CancellationToken ct);
}