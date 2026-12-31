# PCUsageTracker

A small Windows app that shows where your time at the PC goes. It runs in the tray, records which app you're using, and keeps everything on your computer.

![Day view with the timeline and app list](docs/screenshot.png)

## Features

- Time per app for any day, week or month
- A timeline of your day, and a chart with one bar per day for weeks and months
- Categories (Work, Games, Chat, Browser, Media, Other), guessed for common apps and easy to change
- Hiding apps from the lists and charts
- Optional start with Windows

## Install

You need 64-bit Windows 10 or 11.

1. Download the latest `.zip` from [Releases](https://github.com/k1raboshi/PCUsageTracker/releases).
2. Extract it to a folder you'll keep, such as `%LocalAppData%\Programs\PCUsageTracker`.
3. Run `PCUsageTracker.exe`.

To update, choose **Exit** in the tray menu, replace the files in that folder with the new ones, and start the app again. Your history is stored elsewhere, so it stays.

## Using it

- Closing the window doesn't stop tracking. Click the tray icon to open the window again, or right-click it and choose **Exit** to stop.
- To start tracking when you sign in, right-click the tray icon and turn on **Start with Windows**.
- Right-click an app in the list to hide it or change its category. Hidden apps are listed at the bottom, where you can unhide them.

### What counts as usage

Only the app in the active window counts, so two apps never get the same minute. After 5 minutes without mouse or keyboard input, you count as away, and those minutes aren't added. If the active app is playing sound, such as a video, its time keeps counting.

## Your data

The app records:

- the name and file location of each app you use
- the title of its window when you switch to it
- when you started and stopped using it

**Window titles can contain private details**, such as the name of a web page, a document or a chat. They are saved without encryption. Hiding an app only removes it from the lists and charts, and it is still recorded.

The app doesn't send your data anywhere. Everything is in `%LocalAppData%\PCUsageTracker`:

| File | What it is |
|---|---|
| `usage.db` | Your history, as a SQLite database |
| `Backups` | Up to 3 copies of the database, made before updates that change it |
| `errors.log` | Error details, created only if something goes wrong |

To delete your history, exit the app and delete this folder. To uninstall, first turn off **Start with Windows**, then exit and delete the app's folder too.

## Restoring your history after a failed update

1. Exit the app from the tray.
2. Open `%LocalAppData%\PCUsageTracker`.
3. Move `usage.db`, `usage.db-wal` and `usage.db-shm` (if they exist) to another folder.
4. Copy the newest file from `Backups` here and rename it to `usage.db`.
5. Install the fixed version and start the app.

## Building from source

You need Windows and the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```
git clone https://github.com/k1raboshi/PCUsageTracker.git
cd PCUsageTracker
dotnet run --project PCUsageTracker
```

Debug builds keep their data in `%LocalAppData%\PCUsageTracker.Dev`, so they don't touch your real history.

To make a build that runs without .NET installed:

```
dotnet publish PCUsageTracker -c Release -r win-x64 --self-contained -o publish
```

Built with C#, [Avalonia](https://avaloniaui.net), EF Core with SQLite, CsWin32 and NAudio.

## License

[MIT](LICENSE)
