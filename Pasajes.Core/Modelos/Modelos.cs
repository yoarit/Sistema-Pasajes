namespace Pasajes.Core;
public record Bus(int Id, string Placa, int Capacidad);
public record Ruta(int Id, string Origen, string Destino, decimal Precio);
public record Viaje(int Id, int BusId, int RutaId, string Fecha, string Hora, string Placa = "", string Trayecto = "", decimal Precio = 0, int Capacidad = 0);
public record Pasajero(int Id, string Dni, string Nombre);
public record Venta(int Id, int ViajeId, int PasajeroId, int Asiento, decimal Monto = 0, string Estado = "Activo", string Pasajero = "", string Fecha = "");
public record Acceso(string Usuario, string Clave);
public record Cuenta(string Usuario, string Rol, string Token);
