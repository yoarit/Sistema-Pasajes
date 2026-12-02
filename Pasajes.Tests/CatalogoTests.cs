using Pasajes.Core;
using Xunit;
namespace Pasajes.Tests;
public class CatalogoTests : IDisposable
{
    private readonly string archivo=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".db");
    private readonly Catalogo catalogo;
    public CatalogoTests() { catalogo=new Catalogo(new SqliteCatalogo(archivo)); }
    [Fact] public void GuardaBus() { catalogo.GuardarBus(new Bus(0," abc-123 ",40)); Assert.Equal("ABC-123",Assert.Single(catalogo.Buses()).Placa); }
    [Fact] public void RechazaCapacidadInvalida() { Assert.Throws<ArgumentException>(()=>catalogo.GuardarBus(new Bus(0,"ABC-123",0))); }
    [Fact] public void RechazaPlacaDuplicada() { catalogo.GuardarBus(new Bus(0,"ABC-123",40)); Assert.Throws<ArgumentException>(()=>catalogo.GuardarBus(new Bus(0,"abc-123",40))); }
    [Fact] public void GuardaRuta() { catalogo.GuardarRuta(new Ruta(0,"Arequipa","Cusco",65.50m)); Assert.Equal(65.50m,Assert.Single(catalogo.Rutas()).Precio); }
    [Fact] public void RechazaRutaMismaCiudad() { Assert.Throws<ArgumentException>(()=>catalogo.GuardarRuta(new Ruta(0,"Arequipa","arequipa",50))); }
    [Fact] public void EditaYEliminaBus() { catalogo.GuardarBus(new Bus(0,"ABC-123",40)); var bus=Assert.Single(catalogo.Buses()); catalogo.GuardarBus(bus with {Capacidad=50}); Assert.Equal(50,Assert.Single(catalogo.Buses()).Capacidad); catalogo.EliminarBus(bus.Id); Assert.Empty(catalogo.Buses()); }
    public void Dispose() { Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools(); File.Delete(archivo); }
}
