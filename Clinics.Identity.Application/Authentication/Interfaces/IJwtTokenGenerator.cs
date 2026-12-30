using Clinics.Identity.Domain.Entities;

namespace Clinics.Identity.Application.Auth.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}