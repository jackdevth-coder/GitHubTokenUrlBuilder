using System;

namespace GitHubTokenUrlBuilder;

internal static class GitHubUrlBuilder
{
    public static string BuildAuthenticatedUrl(string token, string cloneUrl, string? username)
    {
        token = token.Trim();
        cloneUrl = cloneUrl.Trim();
        username = string.IsNullOrWhiteSpace(username) ? null : username.Trim();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Please enter a GitHub token.");
        }

        if (!Uri.TryCreate(cloneUrl, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException("Please enter a valid Clone HTTPS URL.");
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Clone URL must use HTTP or HTTPS.");
        }

        var user = username ?? GetOwnerFromPath(uri);
        if (string.IsNullOrWhiteSpace(user))
        {
            throw new ArgumentException("Username could not be detected from the clone URL.");
        }

        var userInfo = $"{Uri.EscapeDataString(user)}:{Uri.EscapeDataString(token)}";
        var port = uri.IsDefaultPort ? string.Empty : $":{uri.Port}";

        return $"{uri.Scheme}://{userInfo}@{uri.Host}{port}{uri.PathAndQuery}{uri.Fragment}";
    }

    public static string DetectOwner(string cloneUrl)
    {
        return Uri.TryCreate(cloneUrl.Trim(), UriKind.Absolute, out var uri)
            ? GetOwnerFromPath(uri)
            : string.Empty;
    }

    private static string GetOwnerFromPath(Uri uri)
    {
        var path = uri.AbsolutePath.Trim('/');
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        var slashIndex = path.IndexOf('/', StringComparison.Ordinal);
        return slashIndex < 0 ? path : path[..slashIndex];
    }
}
