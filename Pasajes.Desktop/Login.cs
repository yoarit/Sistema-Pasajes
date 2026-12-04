using System.Net.Http.Json;
using Pasajes.Core;
namespace Pasajes.Desktop;
public class Login : Form
{
    public Cuenta? Cuenta {get;private set;}
    public Login()
    {
        Text="Sistema de Pasajes - Acceso"; Width=380; Height=260; StartPosition=FormStartPosition.CenterScreen;
        var usuario=new TextBox { Width=280,Text="admin" }; var clave=new TextBox { Width=280,UseSystemPasswordChar=true }; var entrar=new Button { Text="Ingresar",Width=280,Height=34 };
        var panel=new FlowLayoutPanel { Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,Padding=new Padding(25),WrapContents=false };
        panel.Controls.AddRange(new Control[]{new Label{Text="Usuario",AutoSize=true},usuario,new Label{Text="Contraseña",AutoSize=true},clave,entrar}); Controls.Add(panel); AcceptButton=entrar;
        entrar.Click+=async (_,_)=>{ entrar.Enabled=false; try { using var api=new HttpClient{BaseAddress=new Uri("http://127.0.0.1:5080/"),Timeout=TimeSpan.FromSeconds(5)}; using var r=await api.PostAsJsonAsync("login",new Acceso(usuario.Text.Trim(),clave.Text)); if(!r.IsSuccessStatusCode) {MessageBox.Show("Credenciales incorrectas.");return;} Cuenta=await r.Content.ReadFromJsonAsync<Cuenta>(); if(Cuenta!=null) DialogResult=DialogResult.OK; } catch(Exception ex){MessageBox.Show(ex.Message);} finally{entrar.Enabled=true;} };
    }
}
