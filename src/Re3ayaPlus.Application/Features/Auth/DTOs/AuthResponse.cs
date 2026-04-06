namespace Re3ayaPlus.Application.Features.Auth.DTOs;

public record AuthResponse(
    string Token,
    string Email,
    string FullName,
    string Role,
    int? ProfileId
);