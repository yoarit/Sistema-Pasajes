using Pasajes.Core;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5080");
var carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaPasajes");
Directory.CreateDirectory(carpeta);
builder.Services.AddSingleton<ICatalogo>(new SqliteCatalogo(Path.Combine(carpeta,"pasajes.db")));
builder.Services.AddSingleton<Catalogo>();
builder.Services.AddSingleton(new SqliteVentas(Path.Combine(carpeta,"pasajes.db")));
var app = builder.Build();
var sesiones = new System.Collections.Concurrent.ConcurrentDictionary<string,string>();
var claveAdmin = Environment.GetEnvironmentVariable("PASAJES_ADMIN_CLAVE") ?? "admin123";
var claveVendedor = Environment.GetEnvironmentVariable("PASAJES_VENDEDOR_CLAVE");
app.MapPost("/login", (Acceso a) => {
    var rol = a.Usuario == "admin" && !string.IsNullOrEmpty(claveAdmin) && a.Clave == claveAdmin ? "Administrador" : a.Usuario == "vendedor" && !string.IsNullOrEmpty(claveVendedor) && a.Clave == claveVendedor ? "Vendedor" : null;
    if(rol == null) return Results.Unauthorized();
    var token=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)); sesiones[token]=rol;
    return Results.Ok(new Cuenta(a.Usuario,rol,token));
});
app.Use(async (ctx,next) => {
    if(ctx.Request.Path == "/login" || ctx.Request.Path == "/") { await next(); return; }
    var cabecera=ctx.Request.Headers.Authorization.ToString();
    if(!cabecera.StartsWith("Bearer ") || !sesiones.TryGetValue(cabecera[7..],out var rol)) { ctx.Response.StatusCode=401; return; }
    if(rol != "Administrador" && ctx.Request.Method != "GET" && (ctx.Request.Path.StartsWithSegments("/buses") || ctx.Request.Path.StartsWithSegments("/rutas") || ctx.Request.Path.StartsWithSegments("/viajes"))) { ctx.Response.StatusCode=403; return; }
    await next();
});
app.MapGet("/", () => "Sistema de pasajes - API local");
app.MapGet("/buses", (Catalogo c) => c.Buses());
app.MapGet("/rutas", (Catalogo c) => c.Rutas());
app.MapPost("/buses", (Bus b, Catalogo c) => Guardar(() => c.GuardarBus(b with { Id=0 })));
app.MapPut("/buses/{id:int}", (int id, Bus b, Catalogo c) => Guardar(() => c.GuardarBus(b with { Id=id })));
app.MapDelete("/buses/{id:int}", (int id, Catalogo c) => Guardar(() => c.EliminarBus(id)));
app.MapPost("/rutas", (Ruta r, Catalogo c) => Guardar(() => c.GuardarRuta(r with { Id=0 })));
app.MapPut("/rutas/{id:int}", (int id, Ruta r, Catalogo c) => Guardar(() => c.GuardarRuta(r with { Id=id })));
app.MapDelete("/rutas/{id:int}", (int id, Catalogo c) => Guardar(() => c.EliminarRuta(id)));
app.MapGet("/viajes", (SqliteVentas s) => s.Viajes());
app.MapPost("/viajes", (Viaje v,SqliteVentas s) => Guardar(()=>s.RegistrarViaje(v)));
app.MapGet("/pasajeros", (SqliteVentas s) => s.Pasajeros());
app.MapPost("/pasajeros", (Pasajero p,SqliteVentas s) => Guardar(()=>s.RegistrarPasajero(p)));
app.MapGet("/ventas", (SqliteVentas s) => s.Ventas());
app.MapGet("/viajes/{id:int}/asientos", (int id,SqliteVentas s) => s.Ocupados(id));
app.MapGet("/viajes/{id:int}/disponibles", (int id, SqliteVentas s) => {
    var viaje = s.Viajes().Find(v => v.Id == id);
    if (viaje is null) return (IResult)Results.NotFound();
    return Results.Ok(Reserva.Disponibles(viaje.Capacidad, s.Ocupados(id)));
});
app.MapPost("/ventas", (Venta v,SqliteVentas s) => Guardar(()=>s.Vender(v)));
app.MapPost("/ventas/{id:int}/cancelar", (int id,SqliteVentas s) => Guardar(()=>s.Cancelar(id)));
app.Run();
static IResult Guardar(Action accion) { try { accion(); return Results.NoContent(); } catch(ArgumentException ex) { return Results.BadRequest(new { error=ex.Message }); } }
