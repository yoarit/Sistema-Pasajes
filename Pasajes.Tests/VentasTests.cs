using Pasajes.Core;
using Xunit;
namespace Pasajes.Tests;
public class VentasTests : IDisposable
{
    readonly string archivo=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".db");
    readonly SqliteVentas ventas;
    readonly int viaje,pasajero;
    public VentasTests(){var c=new Catalogo(new SqliteCatalogo(archivo));c.GuardarBus(new Bus(0,"ABC-123",40));c.GuardarRuta(new Ruta(0,"Arequipa","Cusco",55.50m));ventas=new SqliteVentas(archivo);ventas.RegistrarViaje(new Viaje(0,c.Buses()[0].Id,c.Rutas()[0].Id,DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"),"09:00"));ventas.RegistrarPasajero(new Pasajero(0,"12345678","Pasajero de prueba"));viaje=ventas.Viajes()[0].Id;pasajero=ventas.Pasajeros()[0].Id;}
    [Fact] public void VentaUsaPrecioDeRuta(){ventas.Vender(new Venta(0,viaje,pasajero,1,1));Assert.Equal(55.50m,ventas.Ventas()[0].Monto);}
    [Fact] public void NoPermiteAsientoDuplicado(){ventas.Vender(new Venta(0,viaje,pasajero,1));Assert.Throws<ArgumentException>(()=>ventas.Vender(new Venta(0,viaje,pasajero,1)));}
    [Fact] public void NoPermiteAsientoFueraDeCapacidad(){Assert.Throws<ArgumentException>(()=>ventas.Vender(new Venta(0,viaje,pasajero,41)));}
    [Fact] public void CancelacionLiberaAsiento(){ventas.Vender(new Venta(0,viaje,pasajero,1));ventas.Cancelar(ventas.Ventas()[0].Id);Assert.Empty(ventas.Ocupados(viaje));ventas.Vender(new Venta(0,viaje,pasajero,1));Assert.Single(ventas.Ocupados(viaje));}
    [Fact] public void DniInvalido(){Assert.Throws<ArgumentException>(()=>ventas.RegistrarPasajero(new Pasajero(0,"123","Prueba")));}
    public void Dispose(){Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();File.Delete(archivo);}
}
