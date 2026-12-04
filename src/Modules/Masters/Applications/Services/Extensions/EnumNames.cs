namespace NoMoreTears.Modules.Masters.Applications.Services.Extensions;

/// <summary>
///     Parsing of enum values received as text from clients and other modules.
/// </summary>
internal static class EnumNames
{
    /// <summary>
    ///     Parses the name of a member of <typeparamref name="TEnum"/>, ignoring case.
    ///     Unlike <see cref="Enum.TryParse{TEnum}(string?, bool, out TEnum)"/>, numbers ("7")
    ///     and combinations ("A, B") are rejected, so undefined values never reach the domain.
    /// </summary>
    public static bool TryParse<TEnum>(
        string? value,
        out TEnum result)
        where TEnum : struct, Enum
    {
        var name = value?.Trim();

        foreach (var candidate in Enum.GetNames<TEnum>())
        {
            if (string.Equals(candidate, name, StringComparison.OrdinalIgnoreCase))
            {
                result = Enum.Parse<TEnum>(candidate);
                return true;
            }
        }

        result = default;
        return false;
    }
}
