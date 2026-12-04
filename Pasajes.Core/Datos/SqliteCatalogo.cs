using Microsoft.Data.Sqlite;
namespace Pasajes.Core;
public class SqliteCatalogo : ICatalogo
{
    private readonly string cadena;
    public SqliteCatalogo(string archivo)
    {
        cadena = new SqliteConnectionStringBuilder { DataSource = archivo, ForeignKeys = true }.ToString();
        using var cn = Abrir();
        using var cmd = cn.CreateCommand();
        cmd.CommandText = """
            create table if not exists buses(id integer primary key, placa text not null unique, capacidad integer not null check(capacidad between 1 and 80));
            create table if not exists rutas(id integer primary key, origen text not null collate nocase, destino text not null collate nocase, precio_centavos integer not null check(precio_centavos > 0), unique(origen,destino));
            """;
        cmd.ExecuteNonQuery();
    }
    private SqliteConnection Abrir() { var cn = new SqliteConnection(cadena); cn.Open(); return cn; }
    private void Ejecutar(string sql, params (string Nombre, object Valor)[] parametros)
    {
        using var cn = Abrir(); using var cmd = cn.CreateCommand(); cmd.CommandText = sql;
        foreach (var p in parametros) cmd.Parameters.AddWithValue(p.Nombre, p.Valor);
        try { if(cmd.ExecuteNonQuery() == 0) throw new ArgumentException("Registro no encontrado."); }
        catch(SqliteException ex) when(ex.SqliteErrorCode == 19) { throw new ArgumentException("Registro duplicado o datos inválidos.", ex); }
    }
    public List<Bus> Buses()
    {
        using var cn = Abrir(); using var cmd = cn.CreateCommand(); cmd.CommandText = "select id,placa,capacidad from buses order by id";
        using var r = cmd.ExecuteReader(); var lista = new List<Bus>();
        while(r.Read()) lista.Add(new Bus(r.GetInt32(0),r.GetString(1),r.GetInt32(2))); return lista;
    }
    public List<Ruta> Rutas()
    {
        using var cn = Abrir(); using var cmd = cn.CreateCommand(); cmd.CommandText = "select id,origen,destino,precio_centavos from rutas order by id";
        using var r = cmd.ExecuteReader(); var lista = new List<Ruta>();
        while(r.Read()) lista.Add(new Ruta(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetInt64(3)/100m)); return lista;
    }
    public void GuardarBus(Bus b) => Ejecutar(b.Id == 0 ? "insert into buses(placa,capacidad) values($p,$c)" : "update buses set placa=$p,capacidad=$c where id=$id", ("$p",b.Placa),("$c",b.Capacidad),("$id",b.Id));
    public void GuardarRuta(Ruta r) => Ejecutar(r.Id == 0 ? "insert into rutas(origen,destino,precio_centavos) values($o,$d,$p)" : "update rutas set origen=$o,destino=$d,precio_centavos=$p where id=$id", ("$o",r.Origen),("$d",r.Destino),("$p",(long)(r.Precio*100)),("$id",r.Id));
    public void EliminarBus(int id) => Ejecutar("delete from buses where id=$id",("$id",id));
    public void EliminarRuta(int id) => Ejecutar("delete from rutas where id=$id",("$id",id));
}
