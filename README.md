# SistemaPasajes — avance 1
Sistema de escritorio para administración de pasajes. Primer avance: catálogo de buses y rutas, con registro, edición, eliminación y consulta. C# WinForms, .NET 8, Minimal API y SQLite.

## Ejecutar en Windows
Instalar Visual Studio 2022 con Desarrollo de escritorio de .NET y ASP.NET y desarrollo web; SDK .NET 8. Abrir SistemaPasajes.sln y restaurar NuGet. Desde la carpeta de la solución abrir dos terminales:

```powershell
dotnet run --project Pasajes.API
```

```powershell
dotnet run --project Pasajes.Desktop
```

La API escucha exclusivamente en 127.0.0.1:5080. SQLite crea automáticamente pasajes.db en %LOCALAPPDATA%/SistemaPasajes. No se requiere SQL Server. En la interfaz pulsar Actualizar, registrar y hacer doble clic para editar o eliminar. Para pruebas:

```powershell
dotnet test Pasajes.Tests
```

Las seis pruebas iniciales usan bases SQLite temporales; son pruebas de integración del catálogo. No son evidencia de TDD ni de Moq. No se han ejecutado en el entorno de generación (sin SDK .NET). No exponer la API a internet: todavía no tiene autenticación.

## Siguientes avances
Viajes, pasajeros, venta de pasajes y control de asientos; autenticación, pruebas unitarias con Moq, ciclo TDD real, JMeter, ZAP, usabilidad, cobertura y GitHub Actions. Los datos del sistema web anterior no se migran en este avance.
