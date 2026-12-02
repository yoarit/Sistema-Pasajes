namespace Pasajes.Core;
public interface ICatalogo
{
    List<Bus> Buses();
    List<Ruta> Rutas();
    void GuardarBus(Bus bus);
    void GuardarRuta(Ruta ruta);
    void EliminarBus(int id);
    void EliminarRuta(int id);
}
public class Catalogo(ICatalogo datos)
{
    public List<Bus> Buses() => datos.Buses();
    public List<Ruta> Rutas() => datos.Rutas();
    public void GuardarBus(Bus bus)
    {
        if (string.IsNullOrWhiteSpace(bus.Placa) || bus.Capacidad < 1 || bus.Capacidad > 80)
            throw new ArgumentException("Ingrese placa y capacidad entre 1 y 80.");
        datos.GuardarBus(bus with { Placa = bus.Placa.Trim().ToUpperInvariant() });
    }
    public void GuardarRuta(Ruta ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta.Origen) || string.IsNullOrWhiteSpace(ruta.Destino) ||
            string.Equals(ruta.Origen.Trim(), ruta.Destino.Trim(), StringComparison.OrdinalIgnoreCase) || ruta.Precio <= 0 || ruta.Precio > 10000 || decimal.Round(ruta.Precio,2) != ruta.Precio)
            throw new ArgumentException("Ingrese ciudades diferentes y un precio válido de hasta dos decimales.");
        datos.GuardarRuta(ruta with { Origen = ruta.Origen.Trim(), Destino = ruta.Destino.Trim() });
    }
    public void EliminarBus(int id) => datos.EliminarBus(id);
    public void EliminarRuta(int id) => datos.EliminarRuta(id);
}
