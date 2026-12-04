using Microsoft.Data.Sqlite;
using System.Globalization;
namespace Pasajes.Core;
public class SqliteVentas
{
    readonly string cadena;
    public SqliteVentas(string archivo)
    {
        cadena = new SqliteConnectionStringBuilder { DataSource=archivo, ForeignKeys=true }.ToString();
        using var cn = Abrir();
        using var cmd = Comando(cn, """
        create table if not exists viajes(id integer primary key, bus_id integer not null references buses(id), ruta_id integer not null references rutas(id), fecha text not null, hora text not null, unique(bus_id,fecha,hora));
        create table if not exists pasajeros(id integer primary key, dni text not null unique, nombre text not null);
        create table if not exists ventas(id integer primary key, viaje_id integer not null references viajes(id), pasajero_id integer not null references pasajeros(id), asiento integer not null check(asiento>0), monto integer not null, estado text not null default 'Activo', fecha text not null);
        create unique index if not exists asiento_activo on ventas(viaje_id,asiento) where estado='Activo';
        create trigger if not exists capacidad_vendida before update of capacidad on buses when exists(select 1 from ventas v join viajes j on j.id=v.viaje_id where j.bus_id=old.id and v.estado='Activo' and v.asiento>new.capacidad) begin select raise(abort,'Capacidad inferior a asiento vendido'); end;
        """);
        cmd.ExecuteNonQuery();
    }
    SqliteConnection Abrir() { var cn=new SqliteConnection(cadena); cn.Open(); return cn; }
    static SqliteCommand Comando(SqliteConnection cn,string sql,params (string,object)[] p) { var cmd=cn.CreateCommand(); cmd.CommandText=sql; foreach(var (k,v) in p) cmd.Parameters.AddWithValue(k,v); return cmd; }
    void Ejecutar(string sql,params (string,object)[] p) { using var cn=Abrir(); using var cmd=Comando(cn,sql,p); try { if(cmd.ExecuteNonQuery()==0) throw new ArgumentException("Registro no encontrado o ya cancelado."); } catch(SqliteException e) when(e.SqliteErrorCode==19) { throw new ArgumentException("Registro duplicado o referencia inválida.",e); } }
    public List<Viaje> Viajes() { using var cn=Abrir(); using var cmd=Comando(cn,"select j.id,j.bus_id,j.ruta_id,j.fecha,j.hora,b.placa,r.origen||' - '||r.destino,r.precio_centavos,b.capacidad from viajes j join buses b on b.id=j.bus_id join rutas r on r.id=j.ruta_id order by j.fecha,j.hora"); using var r=cmd.ExecuteReader(); var lista=new List<Viaje>(); while(r.Read()) lista.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetString(3),r.GetString(4),r.GetString(5),r.GetString(6),r.GetInt64(7)/100m,r.GetInt32(8))); return lista; }
    public void RegistrarViaje(Viaje v) { if(!DateOnly.TryParseExact(v.Fecha,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var fecha)||!TimeOnly.TryParseExact(v.Hora,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out _)||fecha<DateOnly.FromDateTime(DateTime.Today)) throw new ArgumentException("Fecha u hora inválida."); Ejecutar("insert into viajes(bus_id,ruta_id,fecha,hora) values($b,$r,$f,$h)",("$b",v.BusId),("$r",v.RutaId),("$f",v.Fecha),("$h",v.Hora)); }
    public List<Pasajero> Pasajeros() { using var cn=Abrir(); using var cmd=Comando(cn,"select id,dni,nombre from pasajeros order by nombre"); using var r=cmd.ExecuteReader(); var lista=new List<Pasajero>(); while(r.Read()) lista.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2))); return lista; }
    public void RegistrarPasajero(Pasajero p) { if(p.Dni==null||p.Dni.Length!=8||!p.Dni.All(c=>c>='0'&&c<='9')||string.IsNullOrWhiteSpace(p.Nombre)) throw new ArgumentException("Ingrese DNI de 8 dígitos y nombre."); Ejecutar("insert into pasajeros(dni,nombre) values($d,$n)",("$d",p.Dni),("$n",p.Nombre.Trim())); }
    public List<int> Ocupados(int viaje) { using var cn=Abrir(); using var cmd=Comando(cn,"select asiento from ventas where viaje_id=$v and estado='Activo'",("$v",viaje)); using var r=cmd.ExecuteReader(); var lista=new List<int>(); while(r.Read()) lista.Add(r.GetInt32(0)); return lista; }
    public void Vender(Venta v) { if(v.Asiento<1) throw new ArgumentException("Asiento inválido."); Ejecutar("insert into ventas(viaje_id,pasajero_id,asiento,monto,fecha) select j.id,$p,$a,r.precio_centavos,$f from viajes j join buses b on b.id=j.bus_id join rutas r on r.id=j.ruta_id where j.id=$v and $a<=b.capacidad and (j.fecha||' '||j.hora)>=$f",("$p",v.PasajeroId),("$a",v.Asiento),("$v",v.ViajeId),("$f",DateTime.Now.ToString("yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture))); }
    public void Cancelar(int id) => Ejecutar("update ventas set estado='Cancelado' where id=$i and estado='Activo'",("$i",id));
    public List<Venta> Ventas() { using var cn=Abrir(); using var cmd=Comando(cn,"select v.id,v.viaje_id,v.pasajero_id,v.asiento,v.monto,v.estado,p.nombre,v.fecha from ventas v join pasajeros p on p.id=v.pasajero_id order by v.id desc"); using var r=cmd.ExecuteReader(); var lista=new List<Venta>(); while(r.Read()) lista.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetInt32(3),r.GetInt64(4)/100m,r.GetString(5),r.GetString(6),r.GetString(7))); return lista; }
}
