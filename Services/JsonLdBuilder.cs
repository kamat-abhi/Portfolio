using System.Text.Encodings.Web;
using System.Text.Json;
using AbhishekKamat.Portfolio.Data;

namespace AbhishekKamat.Portfolio.Services;

/// <summary>
/// Builds the schema.org Person JSON-LD document for the home page — same fields as the
/// approved reference implementation.
/// </summary>
public static class JsonLdBuilder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false,
    };

    public static string Build(PortfolioContent content, string siteUrl)
    {
        var profile = content.Profile;

        var credentials = content.Certifications
            .Select(cert =>
            {
                var credential = new Dictionary<string, object?>
                {
                    ["@type"] = "EducationalOccupationalCredential",
                    ["name"] = cert.Title,
                    ["credentialCategory"] = "certification",
                    ["recognizedBy"] = new Dictionary<string, object?>
                    {
                        ["@type"] = "Organization",
                        ["name"] = cert.Issuer,
                    },
                };
                if (!string.IsNullOrWhiteSpace(cert.CredentialUrl))
                {
                    credential["url"] = cert.CredentialUrl;
                }
                return credential;
            })
            .ToList();

        var employer = content.Experiences.FirstOrDefault(experience => experience.Current)?.Company
                       ?? content.Experiences.FirstOrDefault()?.Company;

        var person = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Person",
            ["name"] = profile.Name,
            ["url"] = siteUrl,
            ["email"] = $"mailto:{profile.Email}",
            ["telephone"] = profile.Phone,
            ["jobTitle"] = profile.Role,
            ["description"] = content.Seo.Description,
            ["address"] = new Dictionary<string, object?>
            {
                ["@type"] = "PostalAddress",
                ["addressLocality"] = content.AddressLocality,
                ["addressCountry"] = content.AddressCountry,
            },
            ["sameAs"] = new[] { profile.LinkedIn, profile.GitHub },
            ["worksFor"] = new Dictionary<string, object?>
            {
                ["@type"] = "Organization",
                ["name"] = employer,
            },
            ["alumniOf"] = content.Education
                .Select(item => new Dictionary<string, object?>
                {
                    ["@type"] = "EducationalOrganization",
                    ["name"] = item.Institution,
                })
                .ToList(),
            ["knowsAbout"] = content.SkillGroups
                .SelectMany(group => group.Skills)
                .Distinct(StringComparer.Ordinal)
                .ToList(),
            ["hasCredential"] = credentials,
        };

        // Escape "<" to keep the JSON-LD payload safe inside a script tag.
        return JsonSerializer.Serialize(person, JsonOptions).Replace("<", "\\u003c", StringComparison.Ordinal);
    }
}
