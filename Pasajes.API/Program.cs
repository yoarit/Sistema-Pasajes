using Pasajes.Core;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5080");
var carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaPasajes");
Directory.CreateDirectory(carpeta);
builder.Services.AddSingleton<ICatalogo>(new SqliteCatalogo(Path.Combine(carpeta,"pasajes.db")));
builder.Services.AddSingleton<Catalogo>();
var app = builder.Build();
app.MapGet("/", () => "Sistema de pasajes - API local");
app.MapGet("/buses", (Catalogo c) => c.Buses());
app.MapGet("/rutas", (Catalogo c) => c.Rutas());
app.MapPost("/buses", (Bus b, Catalogo c) => Guardar(() => c.GuardarBus(b with { Id=0 })));
app.MapPut("/buses/{id:int}", (int id, Bus b, Catalogo c) => Guardar(() => c.GuardarBus(b with { Id=id })));
app.MapDelete("/buses/{id:int}", (int id, Catalogo c) => Guardar(() => c.EliminarBus(id)));
app.MapPost("/rutas", (Ruta r, Catalogo c) => Guardar(() => c.GuardarRuta(r with { Id=0 })));
app.MapPut("/rutas/{id:int}", (int id, Ruta r, Catalogo c) => Guardar(() => c.GuardarRuta(r with { Id=id })));
app.MapDelete("/rutas/{id:int}", (int id, Catalogo c) => Guardar(() => c.EliminarRuta(id)));
app.Run();
static IResult Guardar(Action accion) { try { accion(); return Results.NoContent(); } catch(ArgumentException ex) { return Results.BadRequest(new { error=ex.Message }); } }
