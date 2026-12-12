using TwoKSpeak.App.Settings;

namespace TwoKSpeak.App;

public static class Program
{
    /// <summary>
    /// Installing, updating and uninstalling are the installer's (installer/2kspeak.iss), run by TStore; the app has no
    /// updater of its own. Start-with-Windows still pointing at a copy installed in another folder is
    /// pointed at this one.
    /// </summary>
    [STAThread]
    public static void Main()
    {
        Autostart.RepairPath(Environment.ProcessPath!);
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }
}
