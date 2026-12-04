namespace Pasajes.Desktop;
internal static class Program
{
    [STAThread]
    static void Main() { ApplicationConfiguration.Initialize(); using var login = new Login(); if(login.ShowDialog()==DialogResult.OK && login.Cuenta!=null) Application.Run(new Principal(login.Cuenta)); }
}
