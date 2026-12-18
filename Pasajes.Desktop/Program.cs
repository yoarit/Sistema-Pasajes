namespace Pasajes.Desktop;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        while (true)
        {
            using var login = new Login();
            if (login.ShowDialog() != DialogResult.OK || login.Cuenta == null) return;
            using var principal = new Principal(login.Cuenta);
            Application.Run(principal);
            if (!principal.CerrarSesion) return;
        }
    }
}
