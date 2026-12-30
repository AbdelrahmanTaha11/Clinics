namespace Clinics.Identity.Application.Auth.Commands;

public record RegisterUserCommand(string FullName, string Email, string Password);