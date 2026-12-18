using System.Net.Http.Json;
using Pasajes.Core;
namespace Pasajes.Desktop;
public class Login : Form
{
    public Cuenta? Cuenta { get; private set; }

    public Login()
    {
        Text = "Sistema de Pasajes - Acceso";
        Width = 460; Height = 500;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        Tema.AplicarFormulario(this);

        var franja = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Tema.Cabecera };
        var insignia = new Panel { Location = new Point(26, 26), Size = new Size(52, 52), BackColor = Tema.Acento };
        var iniciales = new Label
        {
            Dock = DockStyle.Fill,
            Text = "SP",
            ForeColor = Tema.Blanquish,
            Font = Tema.Fuente(15, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        insignia.Controls.Add(iniciales);
        var titulo = new Label
        {
            Text = "SISTEMA DE PASAJES",
            AutoSize = true,
            ForeColor = Tema.Blanquish,
            Font = Tema.Fuente(16, FontStyle.Bold),
            Location = new Point(94, 28)
        };
        var subtitulo = new Label
        {
            Text = "Acceso al sistema",
            AutoSize = true,
            ForeColor = Tema.TextoSuave,
            Font = Tema.Fuente(9.5f),
            Location = new Point(96, 58)
        };
        var acento = new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = Tema.Acento };
        var pie = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 30,
            Text = "API local  ·  127.0.0.1:5080",
            ForeColor = Tema.TextoSuave,
            Font = Tema.Fuente(8.5f),
            BackColor = Tema.Cabecera,
            Padding = new Padding(26, 8, 0, 0)
        };
        franja.Controls.AddRange(new Control[] { insignia, titulo, subtitulo });

        var usuario = Caja("Ingrese su usuario");
        usuario.Text = "admin";
        usuario.ForeColor = Tema.Texto;
        usuario.Tag = false;
        var clave = Caja("Ingrese su contraseña");
        clave.UseSystemPasswordChar = true;

        var mostrar = new CheckBox
        {
            Text = "Mostrar contraseña",
            AutoSize = true,
            ForeColor = Tema.TextoSuave,
            Font = Tema.Fuente(9),
            Location = new Point(40, 258),
            BackColor = Tema.Fondo
        };
        mostrar.CheckedChanged += (_, _) => clave.UseSystemPasswordChar = !mostrar.Checked;

        var error = new Label
        {
            Location = new Point(40, 290),
            Size = new Size(380, 30),
            ForeColor = Tema.PeligroClaro,
            Font = Tema.Fuente(9),
            Text = ""
        };

        var entrar = Tema.Boton("Ingresar");
        entrar.Location = new Point(40, 330);
        entrar.Size = new Size(380, 42);
        entrar.Font = Tema.Fuente(10.5f, FontStyle.Bold);

        var lblUsuario = Tema.Etiqueta("Usuario");
        lblUsuario.Location = new Point(40, 126);
        var lblClave = Tema.Etiqueta("Contraseña");
        lblClave.Location = new Point(40, 192);
        usuario.Location = new Point(40, 150);
        clave.Location = new Point(40, 216);
        usuario.Width = 380; clave.Width = 380;

        Controls.AddRange(new Control[] { lblUsuario, usuario, lblClave, clave, mostrar, error, entrar });
        Controls.Add(pie);
        Controls.Add(franja);
        Controls.Add(acento);
        AcceptButton = entrar;

        void LimpiarError() { error.Text = ""; }
        usuario.TextChanged += (_, _) => LimpiarError();
        clave.TextChanged += (_, _) => LimpiarError();

        entrar.Click += async (_, _) =>
        {
            LimpiarError();
            var user = usuario.Tag is false ? usuario.Text.Trim() : "";
            var pass = clave.Tag is false ? clave.Text : "";
            if (user.Length == 0 || pass.Length == 0)
            { error.Text = "Complete usuario y contraseña."; return; }

            entrar.Enabled = false;
            entrar.Text = "Ingresando...";
            try
            {
                using var api = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5080/"), Timeout = TimeSpan.FromSeconds(5) };
                using var r = await api.PostAsJsonAsync("login", new Acceso(user, pass));
                if (!r.IsSuccessStatusCode) { error.Text = "Credenciales incorrectas."; return; }
                Cuenta = await r.Content.ReadFromJsonAsync<Cuenta>();
                if (Cuenta != null) DialogResult = DialogResult.OK;
            }
            catch (Exception) { error.Text = "No se pudo conectar con la API (127.0.0.1:5080)."; }
            finally { entrar.Enabled = true; entrar.Text = "Ingresar"; }
        };
    }

    static TextBox Caja(string placeholder)
    {
        var t = new TextBox();
        Tema.CampoTexto(t);
        t.Height = 32;
        void Marcar()
        {
            t.Text = placeholder;
            t.ForeColor = Tema.TextoSuave;
            t.Tag = true;
        }
        void Escribir()
        {
            t.ForeColor = Tema.Texto;
            t.Tag = false;
        }
        Marcar();
        t.Enter += (_, _) => { if (t.Tag is true) { t.Clear(); Escribir(); } };
        t.Leave += (_, _) => { if (string.IsNullOrWhiteSpace(t.Text)) Marcar(); };
        return t;
    }
}
