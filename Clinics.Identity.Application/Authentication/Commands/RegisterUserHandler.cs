using Clinics.Identity.Application.Auth.DTOs;
using Clinics.Identity.Application.Auth.Interfaces;
using Clinics.Identity.Domain.Entities;
using Clinics.Identity.Domain.Enums;
using Clinics.Shared;

namespace Clinics.Identity.Application.Auth.Commands;

public class RegisterUserHandler(
    IUserRepository userRepository,
    IPasswordService passwordService,
    IJwtTokenGenerator tokenGenerator)
{
    public async Task<Result<AuthResponse>> Handle(RegisterUserCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.FullName) || command.FullName.Trim().Length < 3)
            return Result<AuthResponse>.Failure("Full name must be at least 3 characters.");

        if (string.IsNullOrWhiteSpace(command.Email) || !command.Email.Contains('@') || !command.Email.Contains('.'))
            return Result<AuthResponse>.Failure("A valid email is required.");

        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 6)
            return Result<AuthResponse>.Failure("Password must be at least 6 characters.");

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, ct))
            return Result<AuthResponse>.Failure("Email is already registered.");

        var passwordHash = passwordService.Hash(command.Password);

        // أي تسجيل عام من برة بيكون Patient فقط — ممنوع المستخدم يختار Role لنفسه!
        var user = new User(command.FullName, normalizedEmail, passwordHash, UserRole.Patient);

        userRepository.Add(user);
        await userRepository.SaveChangesAsync(ct);

        var token = tokenGenerator.GenerateToken(user);

        return Result<AuthResponse>.Success(
            new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token));
    }
}