namespace ModularMonolith.Modules.Identity.Contracts;

public record RegisterRequest(string Email, string Password, string FirstName, string LastName);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Email, string FirstName, string LastName);
public record UserDto(Guid Id, string Email, string FirstName, string LastName);
