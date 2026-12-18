# Unidad 7 — Análisis de causa raíz y métricas del pipeline

## 1. Causa raíz de un problema de pruebas (5 porqués)

**Problema observado:** en la prueba de carga con 200 usuarios hilos (`Pruebas/JMeter/resultados.md`), 14 de 4000 muestras fallaron (0.35%): 5 `SocketTimeoutException` en POST /login, 4 `SocketTimeoutException` en GET /viajes y 5 × HTTP 401 en GET /viajes. Además la latencia mediana saltó de 4 ms a 681 ms y el throughput se estancó en ~135 req/s.

**Cadena de 5 porqués:**

1. **¿Por qué fallaron 5 GET /viajes con 401?** → Porque el header `Authorization` llevaba el token `SIN_TOKEN`: la extracción no encontró token en la respuesta.
2. **¿Por qué no había token?** → Porque el POST /login correspondiente nunca devolvió cuerpo: terminó en `SocketTimeoutException` (más de 10 s sin respuesta).
3. **¿Por qué el login tardó más de 10 segundos?** → Porque con 200 hilos concurrentes las solicitudes se acumularon en la cola del servidor (la mediana pasó de 4 ms a 681 ms) y algunas excedieron el timeout del cliente.
4. **¿Por qué se satura la cola y el throughput se estanca en ~135 req/s al pasar de 100 a 200 usuarios?** → Porque el servidor dejó de ganar capacidad: todos los handlers de la Minimal API son **síncronos** y bloquean hilos del thread pool mientras hacen I/O a SQLite; a cierto punto las peticiones esperan en cola en vez de atenderse en paralelo (se verificó que a 100 usuarios había 0% de errores y a 200 el mismo throughput pero con colas).
5. **¿Por qué los handlers bloquean el hilo?** → Porque los endpoints llaman a `SqliteCatalogo`/`SqliteVentas` con operaciones síncronas (`ExecuteNonQuery`/`ExecuteReader`) y el proyecto **no definió requisitos de rendimiento ni una prueba de concurrencia temprana**; el diseño nunca se puso a prueba hasta esta corrida.

**Causa raíz:** diseño de acceso a datos síncrono sobre el thread pool, sin requisito de rendimiento que lo desafiara. Efecto en cascada: los timeouts de login originan los 401 (token `SIN_TOKEN`) — los errores de autenticación son síntoma, no causa.

**Mejora propuesta (no implementada):** convertir los endpoints a I/O asíncrono (`await ExecuteNonQueryAsync`), fijar un requisito tipo "p95 < 500 ms con 50 usuarios" y repetir la corrida de 200 usuarios para verificar que desaparecen los timeouts.

## 2. Métricas e indicadores de calidad del pipeline

**Ejecución de referencia:** run #8 de `ci1` — https://github.com/yoarit/Sistema-Pasajes/actions/runs/49438788317
(commit `b687c52`, disparado por push a `main`, 15/12/2026 01:30)

| Indicador | Valor | Lectura |
|---|---|---|
| Estado del pipeline | **Success (verde)** | Compilación + pruebas + cobertura pasan en cada push a `main` |
| Duración total | **59 s** (job build-test 55 s) | Feedback rápido; no frena el flujo de trabajo |
| Pruebas ejecutadas | 28/28 en verde (100%) | Sin regresiones en el commit evaluado |
| Duración de la suite (local) | 359 ms (`dotnet test`: 4.6 s total) | Suite unitaria ligera → se puede correr en cada commit |
| Cobertura de líneas | **95.69%** (89/93) | Muy por encima del típico 80% de referencia |
| Cobertura de ramas | **87.14%** (61/70) | 9 ramas sin tomar (rutas de error/validación) |
| Artefacto | `reporte-cobertura` (185 KB) | Reporte HTML+Summary disponible para inspección |
| Anotaciones | 1 warning (Node.js 20 deprecado en `checkout@v4`, `setup-dotnet@v4`, `upload-artifact@v4`) | Riesgo de mantenimiento futuro: migrar a versiones con Node 24 |

**Análisis de lo no cubierto (4 líneas, 4.31%):**

| Archivo:línea | Contenido | Por qué no está cubierto | Riesgo |
|---|---|---|---|
| `SqliteCatalogo.cs:40` | `EliminarRuta` (borrado SQL) | Ninguna prueba elimina rutas (la eliminación de buses sí tiene prueba: `EditaYEliminaBus`) | Bajo, pero asimétrico: conviene un `EliminarRuta` de integración |
| `Catalogo.cs:31` | Delegación `EliminarRuta` | Mismo caso: falta la prueba de eliminación de ruta | Bajo |
| `Modelos.cs:7-8` | Declaraciones de los records `Acceso` y `Cuenta` | DTOs sin lógica; los usa la serialización de la API, que no tiene pruebas unitarias | Informativo |

**Lectura global:** el pipeline es confiable (verde, rápido, con cobertura alta) y su señal de calidad debe interpretarse junto con lo que la cobertura **no** mide: la capa `Pasajes.API` y `Pasajes.Desktop` no tienen pruebas automatizadas (se cubren con las pruebas de integración SQLite, la verificación manual de seguridad y la prueba de carga). Por eso la estrategia combina niveles: unitarias (pipeline) + integración + carga (JMeter) + seguridad manual.

**Evidencias:** `TestResults/**/coverage.cobertura.xml` (corrida local con los mismos números 95.69/87.14), run #8 en GitHub Actions y `Pruebas/JMeter/resultados.md`.
