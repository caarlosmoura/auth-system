namespace AuthService.Application.Contracts;

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}
