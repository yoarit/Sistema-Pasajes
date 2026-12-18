using System.Net.Http.Json;
using Pasajes.Core;
namespace Pasajes.Desktop;
public partial class Principal
{
    static DataGridView Grilla() => Tema.NuevaGrilla();
    static ComboBox Combo() => new() { Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
    static FlowLayoutPanel Panel() => Tema.Barra(130);
    static void Campo(FlowLayoutPanel p, string t, Control c) { Tema.CampoTexto(c); p.Controls.Add(Tema.Etiqueta(t)); p.Controls.Add(c); }
    async Task Seguro(FlowLayoutPanel p, Func<Task> f)
    {
        p.Enabled = false;
        try { await f(); estado.Text = "Operación completada."; }
        catch (Exception e) { MessageBox.Show(e.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        finally { p.Enabled = true; }
    }
    void Boton(FlowLayoutPanel p, string t, Func<Task> f, bool peligro = false)
    {
        var b = peligro ? Tema.BotonPeligro(t) : Tema.Boton(t);
        b.Click += async (_, _) => await Seguro(p, f);
        p.Controls.Add(b);
    }
    async Task Enviar(string url, object dato)
    {
        using var r = await api.PostAsJsonAsync(url, dato);
        if (!r.IsSuccessStatusCode) throw new Exception(await r.Content.ReadAsStringAsync());
    }
    async Task<List<T>> Lista<T>(string url) => await api.GetFromJsonAsync<List<T>>(url) ?? new List<T>();
    TabPage CrearViajes(bool admin)
    {
        var tab = new TabPage("Viajes"); Tema.EstilarPestana(tab);
        var p = Panel(); var g = Grilla(); var bus = Combo(); var ruta = Combo();
        var fecha = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 125 };
        var hora = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Width = 85 };
        async Task Cargar()
        {
            g.DataSource = await Lista<Viaje>("viajes");
            if (admin)
            {
                bus.DisplayMember = "Placa"; bus.DataSource = await Lista<Bus>("buses");
                ruta.DataSource = (await Lista<Ruta>("rutas")).Select(r => new { Ruta = r, Texto = r.Origen + " - " + r.Destino }).ToList();
                ruta.DisplayMember = "Texto"; ruta.ValueMember = "Ruta";
            }
        }
        if (admin)
        {
            Campo(p, "Bus", bus); Campo(p, "Ruta", ruta); Campo(p, "Fecha", fecha); Campo(p, "Hora", hora);
            Boton(p, "Registrar", async () =>
            {
                if (bus.SelectedItem is not Bus b || ruta.SelectedValue is not Ruta r) throw new Exception("Seleccione bus y ruta.");
                await Enviar("viajes", new Viaje(0, b.Id, r.Id, fecha.Value.ToString("yyyy-MM-dd"), hora.Value.ToString("HH:mm")));
                await Cargar();
            });
        }
        Boton(p, "Actualizar", Cargar);
        tab.Controls.Add(g); tab.Controls.Add(p);
        tab.Enter += async (_, _) => await Seguro(p, Cargar);
        return tab;
    }
    TabPage CrearPasajeros()
    {
        var tab = new TabPage("Pasajeros"); Tema.EstilarPestana(tab);
        var p = Panel(); var g = Grilla();
        var dni = new TextBox { Width = 120, MaxLength = 8 };
        var nombre = new TextBox { Width = 280 };
        Campo(p, "DNI", dni); Campo(p, "Nombre", nombre);
        async Task Cargar() { g.DataSource = await Lista<Pasajero>("pasajeros"); }
        Boton(p, "Registrar", async () =>
        {
            await Enviar("pasajeros", new Pasajero(0, dni.Text, nombre.Text));
            dni.Clear(); nombre.Clear(); await Cargar();
        });
        Boton(p, "Actualizar", Cargar);
        tab.Controls.Add(g); tab.Controls.Add(p);
        tab.Enter += async (_, _) => await Seguro(p, Cargar);
        return tab;
    }
    TabPage CrearVentas()
    {
        var tab = new TabPage("Venta de pasajes"); Tema.EstilarPestana(tab);
        var p = Panel(); p.Height = 168;
        var g = Grilla();
        var viaje = Combo(); viaje.Width = 320;
        var pasajero = Combo();
        var asiento = Combo(); asiento.Width = 90;
        var precio = new Label { AutoSize = true, ForeColor = Tema.Texto, Font = Tema.Fuente(10, FontStyle.Bold), Margin = new Padding(6, 14, 0, 0) };
        Campo(p, "Viaje", viaje); Campo(p, "Pasajero", pasajero); Campo(p, "Asiento libre", asiento);
        p.Controls.Add(precio);
        async Task Asientos()
        {
            asiento.DataSource = null;
            if (viaje.SelectedValue is not Viaje v) return;
            var ocupados = await Lista<int>($"viajes/{v.Id}/asientos");
            asiento.DataSource = Enumerable.Range(1, v.Capacidad).Except(ocupados).ToList();
            precio.Text = $"Precio: S/ {v.Precio:F2}";
        }
        async Task Cargar()
        {
            viaje.DisplayMember = "Texto"; viaje.ValueMember = "Viaje";
            viaje.DataSource = (await Lista<Viaje>("viajes"))
                .Where(v => string.CompareOrdinal(v.Fecha + " " + v.Hora, DateTime.Now.ToString("yyyy-MM-dd HH:mm")) >= 0)
                .Select(v => new { Viaje = v, Texto = v.Trayecto + " | " + v.Fecha + " " + v.Hora }).ToList();
            pasajero.DisplayMember = "Nombre";
            pasajero.DataSource = await Lista<Pasajero>("pasajeros");
            await Asientos();
            g.DataSource = await Lista<Venta>("ventas");
        }
        Boton(p, "Ver asientos", Asientos);
        Boton(p, "Vender", async () =>
        {
            if (viaje.SelectedValue is not Viaje v || pasajero.SelectedItem is not Pasajero a || asiento.SelectedItem is not int n)
                throw new Exception("Seleccione viaje, pasajero y asiento.");
            if (MessageBox.Show($"Confirmar venta por S/ {v.Precio:F2}?", "Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await Enviar("ventas", new Venta(0, v.Id, a.Id, n));
            await Cargar();
        });
        Boton(p, "Cancelar venta", async () =>
        {
            if (g.CurrentRow?.DataBoundItem is not Venta v) throw new Exception("Seleccione una venta.");
            if (MessageBox.Show("¿Cancelar venta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await Enviar($"ventas/{v.Id}/cancelar", new { });
            await Cargar();
        }, peligro: true);
        Boton(p, "Actualizar", Cargar);
        viaje.SelectionChangeCommitted += async (_, _) => await Seguro(p, Asientos);
        tab.Controls.Add(g); tab.Controls.Add(p);
        tab.Enter += async (_, _) => await Seguro(p, Cargar);
        return tab;
    }
}
