using Clinics.Identity.Application.Auth.DTOs;
using Clinics.Identity.Application.Auth.Interfaces;
using Clinics.Shared;

namespace Clinics.Identity.Application.Auth.Commands;

public class LoginHandler(
    IUserRepository userRepository,
    IPasswordService passwordService,
    IJwtTokenGenerator tokenGenerator)
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Password))
            return Result<AuthResponse>.Failure("Invalid email or password.");

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, ct);

        if (user is null || !passwordService.Verify(user.PasswordHash, command.Password))
            return Result<AuthResponse>.Failure("Invalid email or password.");

        var token = tokenGenerator.GenerateToken(user);

        return Result<AuthResponse>.Success(
            new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token));
    }
}