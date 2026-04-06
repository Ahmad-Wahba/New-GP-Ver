using MediatR;
using Re3ayaPlus.Application.Common.Models;
using Re3ayaPlus.Application.Features.Auth.DTOs;

namespace Re3ayaPlus.Application.Features.Auth.Commands.RegisterPatient;

public record RegisterPatientCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Gender,
    DateTime DateOfBirth,
    string PhoneNumber,
    string? Country,
    string? City,
    string? Street
) : IRequest<Result<AuthResponse>>;