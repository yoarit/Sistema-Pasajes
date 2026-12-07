# SistemaPasajes - avance 3
Sistema de escritorio C# WinForms, .NET 8, Minimal API y SQLite. Catálogo de buses y rutas, viajes, pasajeros, venta, cancelación e historial. Acceso local con dos roles.

## Ejecutar
Visual Studio 2022 con desarrollo de escritorio .NET y ASP.NET, SDK .NET 8. Abrir SistemaPasajes.sln. En PowerShell desde la carpeta de la solución:

```powershell
$env:PASAJES_ADMIN_CLAVE = Read-Host "Clave de administrador para la demostracion"
$env:PASAJES_VENDEDOR_CLAVE = Read-Host "Clave de vendedor para la demostracion"
dotnet run --project Pasajes.API
```
En otra terminal:
```powershell
dotnet run --project Pasajes.Desktop
```
Ingresar con usuario admin o vendedor y su clave configurada. No compartir claves en GitHub. API local 127.0.0.1:5080. La base anterior se conserva en %LOCALAPPDATA%/SistemaPasajes/pasajes.db; las tablas nuevas se crean automáticamente. Hacer copia de respaldo antes de actualizar.

Registrar bus y ruta, programar viaje futuro, registrar pasajero de prueba y vender asiento. Cancelar desde el historial si corresponde. Administrador gestiona catálogo y viajes; vendedor registra pasajeros y ventas. No hay administración de cuentas ni pagos externos. API de demostración local, no desplegar públicamente.

```powershell
dotnet test Pasajes.Tests
```
Se incluyen las pruebas anteriores y cinco nuevas de integración SQLite. No se ejecutaron ni se compiló el proyecto en el entorno de generación. No constituyen evidencia de TDD. Revisar Documentacion/avance-02.md.

## Avance 3 (objetivo 75%)
Incluye pruebas Moq, reglas de disponibilidad, cobertura y GitHub Actions. Ejecutar:
```powershell
dotnet test Pasajes.Tests --collect "XPlat Code Coverage" --logger trx --results-directory TestResults
```
En Actions descargar el artefacto resultados-pruebas para obtener TRX y coverage.cobertura.xml. Revisar Documentacion/avance-03.md. Las guías de JMeter, ZAP y TDD requieren ejecución real; no se incluyen evidencias ficticias. El SDK .NET no está disponible en el entorno de generación, por lo que falta verificar compilación y pruebas.
