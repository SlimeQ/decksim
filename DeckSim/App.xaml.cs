using System.Windows;
using DeckSim.Services;

namespace DeckSim;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        if (SelfInstaller.TryHandleSelfReplace(e.Args))
        {
            return;
        }

        base.OnStartup(e);
    }
}
