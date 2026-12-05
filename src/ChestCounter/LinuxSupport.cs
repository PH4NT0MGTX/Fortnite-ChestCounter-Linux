namespace ChestCounter;

/// <summary>
/// Fortnite on Linux: the Windows game running through Proton, installed by the Epic Games Launcher (eglv2).
/// Its replays are inside the Proton prefix, and its processes are Wine processes.
/// </summary>
public static class LinuxPaths
{
    private const string DemosInPrefix = "pfx/drive_c/users/steamuser/AppData/Local/FortniteGame/Saved/Demos";

    /// <summary>The Demos folder of the Epic launcher's Proton prefix (the first one found, else the usual path).</summary>
    public static string DefaultDemosFolder()
    {
        var dataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME") is { Length: > 0 } x
            ? x
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
        var compat = Path.Combine(dataHome, "com.epicgames.eglv2", "compat", "compatdata");
        var usual = Path.Combine(compat, "Fortnite", DemosInPrefix);
        if (Directory.Exists(usual))
        {
            return usual;
        }
        try
        {
            // Another prefix name: any prefix that has a Fortnite Demos folder.
            foreach (var prefix in Directory.EnumerateDirectories(compat))
            {
                var demos = Path.Combine(prefix, DemosInPrefix);
                if (Directory.Exists(demos))
                {
                    return demos;
                }
            }
        }
        catch
        {
            // no launcher folder: the usual path (shown as missing in the window, can be changed in the settings)
        }
        return usual;
    }
}

/// <summary>Is Fortnite running? On Windows by process name; on Linux by command line (Wine names its threads, so the
/// process name of the game is "GameThread", not "FortniteClient-Win64-Shipping").</summary>
public static class GameProcess
{
    public static bool IsRunning()
    {
        if (OperatingSystem.IsWindows())
        {
            return FortniteWatch.IsFortniteRunning();
        }
        var wanted = Environment.GetEnvironmentVariable("CHESTCOUNTER_GAME_PROCESS") is { Length: > 0 } test ? test : "FortniteClient-Win64-Shipping";
        try
        {
            foreach (var dir in Directory.EnumerateDirectories("/proc"))
            {
                var pid = Path.GetFileName(dir);
                if (pid.Length == 0 || !char.IsDigit(pid[0]))
                {
                    continue;
                }
                try
                {
                    // argv[0] only: the first NUL-separated part of the command line.
                    var bytes = File.ReadAllBytes(Path.Combine(dir, "cmdline"));
                    var end = Array.IndexOf(bytes, (byte)0);
                    var exe = System.Text.Encoding.UTF8.GetString(bytes, 0, end < 0 ? bytes.Length : end);
                    var name = exe[(exe.LastIndexOfAny(new[] { '\\', '/' }) + 1)..];
                    if (name.StartsWith(wanted, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                catch
                {
                    // process gone or not readable: next one
                }
            }
        }
        catch
        {
            // no /proc
        }
        return false;
    }
}
