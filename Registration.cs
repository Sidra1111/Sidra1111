// Run with the .NET 10 SDK: dotnet run --file Registration.cs
using System.ComponentModel.DataAnnotations;

var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "mira@example.org" };
var cases = new (Registration Form, string[] Expected)[]
{
    (new("Eli", "eli@example.org"), []),
    (new(" ", "invalid"), ["Name", "Email"]),
    (new("Mira", " MIRA@example.org "), ["Email"]),
    (new("Jules", ""), ["Email"])
};

foreach (var (form, expected) in cases)
{
    var errors = form.Validate(existing);
    if (!errors.Keys.ToHashSet().SetEquals(expected) || errors.Values.Any(group => group.Length == 0))
        throw new InvalidOperationException($"Expected errors for [{string.Join(", ", expected)}].");
}
Console.WriteLine($"{cases.Length} registration checks passed.");

public sealed record Registration(
    [property: Required, MaxLength(60)] string? Name,
    [property: Required, EmailAddress] string? Email)
{
    public Dictionary<string, string[]> Validate(IReadOnlySet<string> existing)
    {
        var form = new Registration(Name?.Trim(), Email?.Trim());
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(form, new ValidationContext(form), results, validateAllProperties: true);
        if (form.Email is not null && existing.Contains(form.Email))
            results.Add(new ValidationResult("This email is already registered.", [nameof(Email)]));

        return results.SelectMany(result => result.MemberNames.Select(field =>
                (field, message: result.ErrorMessage ?? "Invalid value.")))
            .GroupBy(error => error.field)
            .ToDictionary(group => group.Key, group => group.Select(error => error.message).ToArray());
    }
}
