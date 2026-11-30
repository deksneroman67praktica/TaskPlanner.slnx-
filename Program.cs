using System;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) => Ui.Error(Db.Friendly(e.Exception));
        ApplicationConfiguration.Initialize();
        using (var splash = new SplashForm())
            splash.ShowDialog();
        while (true)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }
            using (var main = new MainForm())
            {
                main.ShowDialog();
                if (!main.LoggedOut) return;
            }
        }
    }
}
