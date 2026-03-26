namespace AuthService.Domain.ValueObjects;

public sealed class Email : IEquatable<Email>
{
    private Email(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Email Create(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ArgumentException("Email is required.", nameof(value));
        }

        try
        {
            _ = new System.Net.Mail.MailAddress(normalized);
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("Email format is invalid.", nameof(value), ex);
        }

        return new Email(normalized);
    }

    public bool Equals(Email? other)
    {
        return other is not null && Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Email other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode(StringComparison.Ordinal);
    }

    public override string ToString()
    {
        return Value;
    }
}
