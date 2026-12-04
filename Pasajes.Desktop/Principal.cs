using System.Net.Http.Json;
using Pasajes.Core;
namespace Pasajes.Desktop;
public partial class Principal : Form
{
    private readonly HttpClient api = new() { BaseAddress = new Uri("http://127.0.0.1:5080/"), Timeout = TimeSpan.FromSeconds(5) };
    private readonly Label estado = new() { Dock=DockStyle.Bottom, Height=32, Text="Inicie la API antes de consultar.", Padding=new Padding(12,6,0,0) };
    public Principal(Cuenta cuenta)
    {
        api.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cuenta.Token);
        Text="Sistema de Pasajes - Administración"; Width=920; Height=620; StartPosition=FormStartPosition.CenterScreen; MinimumSize=new Size(750,450);
        var titulo=new Label { Text="SISTEMA DE PASAJES  |  Administración", Dock=DockStyle.Top, Height=62, BackColor=Color.FromArgb(30,58,84), ForeColor=Color.White, Font=new Font("Segoe UI",16,FontStyle.Bold), Padding=new Padding(18,17,0,0) };
        var tabs=new TabControl { Dock=DockStyle.Fill, Font=new Font("Segoe UI",10) };
        if(cuenta.Rol == "Administrador") { tabs.TabPages.Add(CrearModulo(false)); tabs.TabPages.Add(CrearModulo(true)); }
        tabs.TabPages.Add(CrearViajes(cuenta.Rol == "Administrador")); tabs.TabPages.Add(CrearPasajeros()); tabs.TabPages.Add(CrearVentas());
        Controls.Add(tabs); Controls.Add(estado); Controls.Add(titulo);
    }
    private TabPage CrearModulo(bool ruta)
    {
        var recurso=ruta?"rutas":"buses";
        var pagina=new TabPage(ruta?"Rutas":"Buses") { Padding=new Padding(12) };
        var tabla=new DataGridView { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, SelectionMode=DataGridViewSelectionMode.FullRowSelect, MultiSelect=false, BackgroundColor=Color.White };
        var a=new TextBox { Width=150 }; var b=new TextBox { Width=150 }; var precio=new NumericUpDown { Width=100, DecimalPlaces=2, Maximum=10000, Minimum=0 }; var capacidad=new NumericUpDown { Width=100, Minimum=1, Maximum=80, Value=40 };
        int id=0;
        var panel=new FlowLayoutPanel { Dock=DockStyle.Top, Height=115, AutoScroll=true, Padding=new Padding(5), WrapContents=true };
        void Campo(string texto, Control control) { panel.Controls.Add(new Label { Text=texto, AutoSize=true, Margin=new Padding(5,8,3,0) }); panel.Controls.Add(control); }
        Campo(ruta?"Origen":"Placa",a); if(ruta) { Campo("Destino",b); Campo("Precio S/",precio); } else Campo("Capacidad",capacidad);
        void Limpiar() { id=0; a.Clear(); b.Clear(); precio.Value=0; capacidad.Value=40; tabla.ClearSelection(); }
        async Task Cargar() { tabla.DataSource=ruta ? (object?)await api.GetFromJsonAsync<List<Ruta>>(recurso) : await api.GetFromJsonAsync<List<Bus>>(recurso); Limpiar(); estado.Text="Datos actualizados."; }
        async Task Ejecutar(Func<Task> accion) { panel.Enabled=false; tabla.Enabled=false; try { await accion(); } catch(Exception ex) { estado.Text="No se pudo completar la operación."; MessageBox.Show(ex.Message,"Aviso"); } finally { panel.Enabled=true; tabla.Enabled=true; } }
        async Task Revisar(HttpResponseMessage respuesta) { using(respuesta) { if(!respuesta.IsSuccessStatusCode) throw new Exception(await respuesta.Content.ReadAsStringAsync()); } }
        void Boton(string texto, Func<Task> accion) { var boton=new Button { Text=texto, AutoSize=true, Height=32 }; boton.Click+=async (_,_)=>await Ejecutar(accion); panel.Controls.Add(boton); }
        Boton("Actualizar",Cargar);
        Boton("Nuevo",()=>{Limpiar();return Task.CompletedTask;});
        Boton("Guardar",async ()=>{ object dato=ruta ? new Ruta(id,a.Text,b.Text,precio.Value) : new Bus(id,a.Text,(int)capacidad.Value); await Revisar(id==0 ? await api.PostAsJsonAsync(recurso,dato) : await api.PutAsJsonAsync($"{recurso}/{id}",dato)); await Cargar(); });
        Boton("Eliminar",async ()=>{if(id==0) { MessageBox.Show("Seleccione un registro haciendo doble clic.");return; } if(MessageBox.Show("¿Eliminar registro?","Confirmar",MessageBoxButtons.YesNo)==DialogResult.Yes) {await Revisar(await api.DeleteAsync($"{recurso}/{id}"));await Cargar();}});
        tabla.CellDoubleClick+=(_,e)=>{if(e.RowIndex<0)return; var dato=tabla.Rows[e.RowIndex].DataBoundItem; if(dato is Bus bus) {id=bus.Id;a.Text=bus.Placa;capacidad.Value=bus.Capacidad;} else if(dato is Ruta r) {id=r.Id;a.Text=r.Origen;b.Text=r.Destino;precio.Value=r.Precio;} estado.Text="Editando registro "+id;};
        pagina.Controls.Add(tabla); pagina.Controls.Add(panel); pagina.Controls.Add(new Label { Dock=DockStyle.Bottom, Height=25, Text="Doble clic en una fila para editar o eliminar." });
        pagina.Enter+=async (_,_)=>await Ejecutar(Cargar);
        return pagina;
    }
}
