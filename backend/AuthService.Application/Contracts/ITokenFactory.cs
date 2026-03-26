using AuthService.Application.DTOs;
using AuthService.Domain.Entities;

namespace AuthService.Application.Contracts;

public interface ITokenFactory
{
    AuthTokensDto Create(User user, DateTimeOffset nowUtc);
    string HashRefreshToken(string refreshToken);
}
