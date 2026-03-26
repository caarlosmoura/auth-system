using AuthService.Application.DTOs;

namespace AuthService.Api.Contracts;

public sealed record AuthResponse(Guid UserId, string Email, AuthTokensDto Tokens)
{
    public static AuthResponse From(AuthResultDto result)
    {
        return new AuthResponse(result.UserId, result.Email, result.Tokens);
    }
}
