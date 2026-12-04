using System.Globalization;
using NoMoreTears.Modules.Notification.Applications.Services.Emails;
using NoMoreTears.Modules.Notification.Domain;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers;

/// <summary>
///     Builds the <c>Data</c> of a notification with culture-independent values; empty values are skipped.
/// </summary>
/// <remarks>
///     Values longer than <see cref="NotificationRules.MaxDataValueLength"/> are shortened, so a publisher that
///     raises its own limit never makes the event unprocessable (it would fail every retry and land in the error queue).
/// </remarks>
internal static class NotificationData
{
    private const string Ellipsis = "…";

    public static IReadOnlyDictionary<string, string> Of(params (string Key, object? Value)[] entries)
    {
        var data = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (key, value) in entries)
        {
            var text = value switch
            {
                null => null,
                Guid id => id.ToString("D", CultureInfo.InvariantCulture),
                DateTimeOffset moment => EmailModels.FormatMoment(moment),
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString()
            };

            if (!string.IsNullOrEmpty(text))
            {
                data[key] = Truncate(text);
            }
        }

        return data;
    }

    private static string Truncate(string text) =>
        text.Length <= NotificationRules.MaxDataValueLength
            ? text
            : string.Concat(text.AsSpan(0, NotificationRules.MaxDataValueLength - Ellipsis.Length), Ellipsis);
}
