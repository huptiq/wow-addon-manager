namespace HupAddonManager.Core.Search;

public sealed record SourceSuggestion(string Provider, string ProjectId, string Name, string SourceName, string Link, bool ForFlavor);

public static class SourceSuggester
{
    private static readonly string[] ProviderOrder = { "github", "wowup", "curseforge", "wowinterface", "tukui", "wago" };

    public static string Normalize(string? s) =>
        new string((s ?? "").ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());

    public static string BaseName(string name)
    {
        var cut = name.Length;
        foreach (var sep in new[] { ":", " - ", " (", " | ", " [" })
        {
            var i = name.IndexOf(sep, StringComparison.Ordinal);
            if (i > 0 && i < cut) cut = i;
        }
        return name[..cut];
    }

    public static SourceSuggestion? Pick(string folderName, string? title, IEnumerable<SearchResult> results, Func<string, string, bool> isTracked)
    {
        var wanted = new HashSet<string> { Normalize(folderName) };
        if (Normalize(title) is { Length: > 0 } t) wanted.Add(t);
        wanted.Remove("");
        if (wanted.Count == 0) return null;

        bool InstallsFolder(SearchResult r) => r.Folders.Any(f => f.Equals(folderName, StringComparison.OrdinalIgnoreCase));

        var best = results
            .Where(r => !string.IsNullOrEmpty(r.Link) && !string.IsNullOrEmpty(r.ProjectId))
            .Where(r => InstallsFolder(r) ||
                        wanted.Contains(Normalize(r.Name)) ||
                        wanted.Contains(Normalize(BaseName(r.Name))) ||
                        (r.Provider == "github" && wanted.Contains(Normalize(r.ProjectId.Split('/').Last()))))
            .Where(r => !isTracked(r.Provider, r.ProjectId))
            .OrderByDescending(r => r.ForFlavor == true)
            .ThenByDescending(InstallsFolder)
            .ThenBy(r => Array.IndexOf(ProviderOrder, r.Provider) is var i && i < 0 ? 99 : i)
            .FirstOrDefault();

        return best == null ? null
            : new SourceSuggestion(best.Provider, best.ProjectId, best.Name, best.SourceName, best.Link, best.ForFlavor == true);
    }
}
