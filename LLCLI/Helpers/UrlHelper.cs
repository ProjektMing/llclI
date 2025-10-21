namespace LLCLI.Helpers;

internal static class UrlHelper
{
    internal static string FormatUrl(DefaultOptions options)
    {
        ArgumentNullException.ThrowIfNull(options.Url, nameof(options.Url));
        return options.Url.Replace("{key}", Uri.EscapeDataString(options.Key ?? string.Empty));
    }
}
