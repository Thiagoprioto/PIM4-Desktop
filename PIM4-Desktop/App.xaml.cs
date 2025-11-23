using System.Configuration;
using System.Data;
using System.Windows;

namespace PIM4_Desktop
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Inicia manualmente a tela de login
            LoginWindow login = new LoginWindow();
            login.Show();
        }
    }

}
