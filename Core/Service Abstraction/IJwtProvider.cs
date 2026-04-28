using JuniorFootball.Domain.Entities;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IJwtProvider
{
    string GenerateToken(ApplicationUser user);
}