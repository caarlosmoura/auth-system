namespace AuthService.Application.DTOs;

public sealed record AuthResultDto(
    Guid UserId,
    string Email,
    AuthTokensDto Tokens);
