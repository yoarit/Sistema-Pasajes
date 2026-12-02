namespace Pasajes.Core;
public record Bus(int Id, string Placa, int Capacidad);
public record Ruta(int Id, string Origen, string Destino, decimal Precio);
