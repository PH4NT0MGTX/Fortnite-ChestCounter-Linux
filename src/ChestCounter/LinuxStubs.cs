namespace ChestCounter;

/// <summary>
/// Linux build only: the WebView2 window does not exist there, the interface opens in a browser (GuiServer.Open).
/// Every call site already checks OperatingSystem.IsWindows(), so these are never reached; they only let it compile.
/// </summary>
public static class GuiWindow
{
    public static volatile bool MinimizeToTray;

    public static bool Available() => false;

    public static void Start(string url, string cacheFolder, string title, bool startHidden, Action quit, Func<string> closeQuestion, Func<string> closeTitle, Func<string> openText, Func<string> quitText, Func<string> trayNotice)
    {
    }

    public static void Restore()
    {
    }

    public static void Close()
    {
    }
}
