using System.Text;
using System.Text.RegularExpressions;

namespace AbhishekKamat.Portfolio.Services;

public sealed record ContactFieldErrors(string? Name, string? Email, string? Subject, string? Message)
{
    public bool HasErrors => Name is not null || Email is not null || Subject is not null || Message is not null;

    public static readonly ContactFieldErrors None = new(null, null, null, null);
}

/// <summary>
/// Contact form validation rules and exact error messages (ported 1:1 from the approved
/// reference validation schema). Values are trimmed before validation, exactly like the
/// reference (z.string().trim()).
/// </summary>
public static partial class ContactValidator
{
    public const string NameMin = "Please enter your name (at least 2 characters).";
    public const string NameMax = "Name must be under 80 characters.";
    public const string EmailRequired = "Please enter your email address.";
    public const string EmailInvalid = "Please enter a valid email address.";
    public const string EmailMax = "Email must be under 160 characters.";
    public const string SubjectMin = "Please add a short subject.";
    public const string SubjectMax = "Subject must be under 120 characters.";
    public const string MessageMin = "Tell me a little more — at least 20 characters.";
    public const string MessageMax = "Message must be under 2000 characters.";

    [GeneratedRegex(@"^(?!\.)(?!.*\.\.)([A-Za-z0-9_'+\-.]*)[A-Za-z0-9_+\-]@([A-Za-z0-9][A-Za-z0-9\-]*\.)+[A-Za-z]{2,}$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailPattern();

    public static string Trim(string? value) => (value ?? string.Empty).Trim();

    public static string? ValidateName(string? raw)
    {
        var value = Trim(raw);
        if (value.Length < 2) return NameMin;
        if (value.Length > 80) return NameMax;
        return null;
    }

    public static string? ValidateEmail(string? raw)
    {
        var value = Trim(raw);
        if (value.Length < 1) return EmailRequired;
        if (!EmailPattern().IsMatch(value)) return EmailInvalid;
        if (value.Length > 160) return EmailMax;
        return null;
    }

    public static string? ValidateSubject(string? raw)
    {
        var value = Trim(raw);
        if (value.Length < 3) return SubjectMin;
        if (value.Length > 120) return SubjectMax;
        return null;
    }

    public static string? ValidateMessage(string? raw)
    {
        var value = Trim(raw);
        if (value.Length < 20) return MessageMin;
        if (value.Length > 2000) return MessageMax;
        return null;
    }

    public static ContactFieldErrors ValidateAll(string? name, string? email, string? subject, string? message) =>
        new(ValidateName(name), ValidateEmail(email), ValidateSubject(subject), ValidateMessage(message));

    /// <summary>
    /// Builds the mailto: draft from trimmed values, using the same percent-encoding rules
    /// as JavaScript's encodeURIComponent so the resulting URL matches the approved site:
    /// <c>Hi {recipient first name},\r\n\r\n{message}\r\n\r\n— {name}\r\n{email}</c>.
    /// </summary>
    public static string BuildMailto(string recipientFullName, string recipientEmail, string name, string email, string subject, string message)
    {
        var trimmedName = Trim(name);
        var trimmedEmail = Trim(email);
        var trimmedSubject = Trim(subject);
        var trimmedMessage = Trim(message);
        var recipientFirstName = Trim(recipientFullName).Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "there";
        var body = $"Hi {recipientFirstName},\r\n\r\n{trimmedMessage}\r\n\r\n— {trimmedName}\r\n{trimmedEmail}";
        return $"mailto:{recipientEmail}?subject={EncodeUriComponent(trimmedSubject)}&body={EncodeUriComponent(body)}";
    }

    /// <summary>Percent-encodes a string exactly like JavaScript's encodeURIComponent.</summary>
    public static string EncodeUriComponent(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        var bytes = Encoding.UTF8.GetBytes(value);
        var builder = new StringBuilder(bytes.Length * 3);
        foreach (var b in bytes)
        {
            var c = (char)b;
            if (c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_' or '.' or '!' or '~' or '*' or '\'' or '(' or ')')
            {
                builder.Append(c);
            }
            else
            {
                builder.Append('%').Append(b.ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        return builder.ToString();
    }
}
