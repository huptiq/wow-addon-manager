namespace HupAddonManager.Core.Providers;

public static class KnownSources
{
    private static readonly Dictionary<string, (string Provider, string ProjectId)> ByFolder = new(StringComparer.OrdinalIgnoreCase)
    {
        ["QuestieDB"] = ("github", "Questie/QuestieDB"),
    };

    public static bool TryGet(string folderName, out (string Provider, string ProjectId) source) =>
        ByFolder.TryGetValue(folderName, out source);
}
