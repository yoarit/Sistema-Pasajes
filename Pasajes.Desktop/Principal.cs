using System.Net.Http.Json;
using Pasajes.Core;
namespace Pasajes.Desktop;
public partial class Principal : Form
{
    private readonly HttpClient api = new() { BaseAddress = new Uri("http://127.0.0.1:5080/"), Timeout = TimeSpan.FromSeconds(5) };
    private readonly Label estado = Tema.Estado("Inicie la API antes de consultar.");
    public bool CerrarSesion { get; private set; }
    public Principal(Cuenta cuenta)
    {
        api.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cuenta.Token);
        Text = "Sistema de Pasajes - Administración";
        Width = 1000; Height = 660;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(800, 500);
        Tema.AplicarFormulario(this);

        var cabecera = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Tema.Cabecera };
        var titulo = new Label
        {
            Dock = DockStyle.Fill,
            Text = "SISTEMA DE PASAJES   |   " + (cuenta.Rol == "Administrador" ? "Administración" : "Ventas") + "   ·   " + cuenta.Usuario,
            ForeColor = Tema.Blanquish,
            Font = Tema.Fuente(15, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0)
        };
        var salir = new Button
        {
            Text = "Cerrar sesión",
            Dock = DockStyle.Right,
            Width = 140,
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Cabecera,
            ForeColor = Tema.Texto,
            Font = Tema.Fuente(9.5f),
            Cursor = Cursors.Hand
        };
        salir.FlatAppearance.BorderSize = 0;
        salir.FlatAppearance.MouseOverBackColor = Tema.Panel;
        salir.FlatAppearance.MouseDownBackColor = Tema.AcentoOscuro;
        salir.Click += (_, _) =>
        {
            if (MessageBox.Show("¿Cerrar sesión?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { CerrarSesion = true; Close(); }
        };
        cabecera.Controls.Add(titulo);
        cabecera.Controls.Add(salir);
        var franja = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = Tema.Acento };

        var tabs = new TabControl { Dock = DockStyle.Fill };
        Tema.EstilarTabControl(tabs);
        if (cuenta.Rol == "Administrador") { tabs.TabPages.Add(CrearModulo(false)); tabs.TabPages.Add(CrearModulo(true)); }
        tabs.TabPages.Add(CrearViajes(cuenta.Rol == "Administrador"));
        tabs.TabPages.Add(CrearPasajeros());
        tabs.TabPages.Add(CrearVentas());

        Controls.Add(tabs);
        Controls.Add(franja);
        Controls.Add(cabecera);
        Controls.Add(estado);
    }
    private TabPage CrearModulo(bool ruta)
    {
        var recurso = ruta ? "rutas" : "buses";
        var pagina = new TabPage(ruta ? "Rutas" : "Buses");
        Tema.EstilarPestana(pagina);

        var tabla = Tema.NuevaGrilla();
        var a = new TextBox { Width = 160 };
        var b = new TextBox { Width = 160 };
        var precio = new NumericUpDown { Width = 110, DecimalPlaces = 2, Maximum = 10000, Minimum = 0 };
        var capacidad = new NumericUpDown { Width = 110, Minimum = 1, Maximum = 80, Value = 40 };
        Tema.CampoTexto(a); Tema.CampoTexto(b); Tema.CampoTexto(precio); Tema.CampoTexto(capacidad);
        int id = 0;

        var panel = Tema.Barra(124);
        void Campo(string texto, Control control) { panel.Controls.Add(Tema.Etiqueta(texto)); panel.Controls.Add(control); }
        Campo(ruta ? "Origen" : "Placa", a);
        if (ruta) { Campo("Destino", b); Campo("Precio S/", precio); } else Campo("Capacidad", capacidad);

        void Limpiar() { id = 0; a.Clear(); b.Clear(); precio.Value = 0; capacidad.Value = 40; tabla.ClearSelection(); }
        async Task Cargar()
        {
            tabla.DataSource = ruta ? (object?)await api.GetFromJsonAsync<List<Ruta>>(recurso) : await api.GetFromJsonAsync<List<Bus>>(recurso);
            Limpiar(); estado.Text = "Datos actualizados.";
        }
        async Task Ejecutar(Func<Task> accion)
        {
            panel.Enabled = false; tabla.Enabled = false;
            try { await accion(); }
            catch (Exception ex) { estado.Text = "No se pudo completar la operación."; MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { panel.Enabled = true; tabla.Enabled = true; }
        }
        async Task Revisar(HttpResponseMessage respuesta)
        {
            using (respuesta) { if (!respuesta.IsSuccessStatusCode) throw new Exception(await respuesta.Content.ReadAsStringAsync()); }
        }
        void Boton(string texto, Func<Task> accion, bool peligro = false)
        {
            var boton = peligro ? Tema.BotonPeligro(texto) : Tema.Boton(texto);
            boton.Click += async (_, _) => await Ejecutar(accion);
            panel.Controls.Add(boton);
        }
        Boton("Actualizar", Cargar);
        Boton("Nuevo", () => { Limpiar(); return Task.CompletedTask; });
        Boton("Guardar", async () =>
        {
            object dato = ruta ? new Ruta(id, a.Text, b.Text, precio.Value) : new Bus(id, a.Text, (int)capacidad.Value);
            await Revisar(id == 0 ? await api.PostAsJsonAsync(recurso, dato) : await api.PutAsJsonAsync($"{recurso}/{id}", dato));
            await Cargar();
        });
        Boton("Eliminar", async () =>
        {
            if (id == 0) { MessageBox.Show("Seleccione un registro haciendo doble clic.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("¿Eliminar registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { await Revisar(await api.DeleteAsync($"{recurso}/{id}")); await Cargar(); }
        }, peligro: true);
        tabla.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var dato = tabla.Rows[e.RowIndex].DataBoundItem;
            if (dato is Bus bus) { id = bus.Id; a.Text = bus.Placa; capacidad.Value = bus.Capacidad; }
            else if (dato is Ruta r) { id = r.Id; a.Text = r.Origen; b.Text = r.Destino; precio.Value = r.Precio; }
            estado.Text = "Editando registro " + id;
        };
        var ayuda = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 28,
            Text = "Doble clic en una fila para editar o eliminar.",
            ForeColor = Tema.TextoSuave,
            Font = Tema.Fuente(9),
            Padding = new Padding(14, 7, 0, 0)
        };
        pagina.Controls.Add(tabla);
        pagina.Controls.Add(panel);
        pagina.Controls.Add(ayuda);
        pagina.Enter += async (_, _) => await Ejecutar(Cargar);
        return pagina;
    }
}
