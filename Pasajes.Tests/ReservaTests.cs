using Xunit;
using Pasajes.Core;
namespace Pasajes.Tests;
public class ReservaTests
{
    [Fact] public void ExcluyeOcupados() => Assert.Equal(new[]{1,3}, Reserva.Disponibles(4,new[]{2,4}));
    [Fact] public void BusLleno() => Assert.Empty(Reserva.Disponibles(2,new[]{1,2}));
    [Fact] public void BusVacio() => Assert.Equal(new[]{1},Reserva.Disponibles(1,Array.Empty<int>()));
    [Theory] [InlineData(0)] [InlineData(81)]
    public void CapacidadInvalida(int capacidad) => Assert.Throws<ArgumentException>(()=>Reserva.Disponibles(capacidad,Array.Empty<int>()));
}
