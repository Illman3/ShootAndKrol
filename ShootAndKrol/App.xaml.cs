using System.Windows;
using ShootAndKrol.view;

namespace ShootAndKrol
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AuthWindow auth = new AuthWindow();
            auth.Show();
        }
    }
}