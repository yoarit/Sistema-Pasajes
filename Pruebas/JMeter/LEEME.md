# Plan de carga local (ejecutado)

Usar únicamente la API local propia y datos ficticios. Iniciar API según README.

**Plan ejecutado:** `carga-api.jmx` (JMeter 5.6.3, Java 8):

- Thread Group parametrizado: `${__P(usuarios)}` hilos, ramp-up 10–15 s, 10 iteraciones.
- HTTP Request `POST /login` con JSON de usuario y clave de demostración (no guardar claves en repositorio), Header Manager `Content-Type: application/json`, aserción de respuesta 200 y extracción del token con post-procesador JSR223 (Groovy) — el JSON Extractor `$.token` falló con *"json can not be null or empty"* pese a existir el body; se registró la desviación.
- HTTP Request `GET /viajes` con `Authorization: Bearer ${token}` y aserción de respuesta 200.
- Salida CSV (`.jtl`) por corrida; correr con 5, 10, 20, 50, 100 y 200 usuarios.

**Resultados y análisis:** ver `resultados.md` (métricas p50/p95/p99, throughput y límite encontrado a 200 usuarios). Evidencia cruda: `resultados-*.jtl` y `jmeter-*.log`.
