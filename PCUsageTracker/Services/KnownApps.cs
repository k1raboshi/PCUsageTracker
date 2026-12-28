using System;
using System.Collections.Generic;
using System.Linq;

using PCUsageTracker.Data;

namespace PCUsageTracker.Services;

public static class KnownApps
{
    private static readonly Dictionary<AppCategory, string[]> Apps = new()
    {
        [AppCategory.Work] =
    [
        // code
        "Code", "Cursor", "devenv", "rider64", "idea64", "pycharm64", "webstorm64",
        "phpstorm64", "clion64", "goland64", "datagrip64", "studio64", "sublime_text",
        "notepad++", "WindowsTerminal", "GitHubDesktop", "Postman", "dbeaver", "Passenger",
        // office
        "WINWORD", "EXCEL", "POWERPNT", "ONENOTE", "OUTLOOK", "olk", "Notion", "Obsidian",
        // design
        "Figma", "Photoshop", "Illustrator", "blender",
    ],
        [AppCategory.Games] =
        ["steam", "steamwebhelper", "Minecraft.Windows"],
        [AppCategory.Chat] =
        ["Discord", "Telegram", "WhatsApp", "Signal", "Viber", "Slack", "ms-teams", "Zoom"],
        [AppCategory.Browser] =
        ["chrome", "msedge", "firefox", "opera", "brave", "vivaldi"],
        [AppCategory.Media] =
        ["Spotify", "vlc", "mpv", "mpc-hc64", "obs64"],
        [AppCategory.Other] =
        ["explorer", "Taskmgr", "ShellExperienceHost", "SnippingTool", "PCUsageTracker"],
    };

    private static readonly Dictionary<string, AppCategory> Categories = Apps
        .SelectMany(p => p.Value, (p, name) => (Name: name, Category: p.Key))
        .ToDictionary(x => x.Name, x => x.Category, StringComparer.OrdinalIgnoreCase);

    private static readonly string[] GameFolders =
    [@"\steamapps\common\", @"\Epic Games\", @"\XboxGames\", @"\Riot Games\"];

    public static AppCategory? Guess(string processName, string? exePath)
    {
        if (Categories.TryGetValue(processName, out var category)) return category;

        var isGame = exePath is not null && GameFolders.Any(folder =>
            exePath.Contains(folder, StringComparison.OrdinalIgnoreCase));

        return isGame ? AppCategory.Games : null;
    }
}
