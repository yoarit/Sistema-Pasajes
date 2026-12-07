using Moq;
using Xunit;
using Pasajes.Core;
namespace Pasajes.Tests;
public class CatalogoMockTests
{
    [Theory]
    [InlineData(1)] [InlineData(80)]
    public void CapacidadValida(int capacidad)
    {
        var datos = new Mock<ICatalogo>();
        var esperado = new Bus(0, "ABC-123", capacidad);
        datos.Setup(d => d.GuardarBus(esperado));
        var servicio = new Catalogo(datos.Object);
        servicio.GuardarBus(new Bus(0, " abc-123 ", capacidad));
        datos.Verify(d => d.GuardarBus(esperado), Times.Once);
    }
    [Theory]
    [InlineData(0)] [InlineData(81)]
    public void CapacidadInvalida(int capacidad)
    {
        var datos = new Mock<ICatalogo>();
        var servicio = new Catalogo(datos.Object);
        Assert.Throws<ArgumentException>(() => servicio.GuardarBus(new Bus(0,"ABC-123",capacidad)));
        datos.Verify(d => d.GuardarBus(It.IsAny<Bus>()), Times.Never);
    }
    [Fact]
    public void ConsultaBuses()
    {
        var datos = new Mock<ICatalogo>();
        datos.Setup(d => d.Buses()).Returns(new List<Bus> { new(1,"ABC-123",40) });
        var servicio = new Catalogo(datos.Object);
        var resultado = servicio.Buses();
        Assert.Equal(40, Assert.Single(resultado).Capacidad);
        datos.Verify(d => d.Buses(), Times.Once);
    }
    [Theory]
    [InlineData("0")] [InlineData("10000.01")] [InlineData("1.001")]
    public void PrecioInvalido(string precio)
    {
        var datos = new Mock<ICatalogo>();
        var servicio = new Catalogo(datos.Object);
        var monto = decimal.Parse(precio, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Throws<ArgumentException>(() => servicio.GuardarRuta(new Ruta(0,"Arequipa","Cusco",monto)));
        datos.Verify(d => d.GuardarRuta(It.IsAny<Ruta>()), Times.Never);
    }
}
