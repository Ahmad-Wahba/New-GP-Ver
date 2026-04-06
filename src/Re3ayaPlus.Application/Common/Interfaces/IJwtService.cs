using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(string userId, string email, string role, int? profileId);
}