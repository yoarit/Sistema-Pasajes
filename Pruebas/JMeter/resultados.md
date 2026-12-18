# Resultados de pruebas de carga — JMeter

**Fecha:** 17/12/2026 · **Herramienta:** Apache JMeter 5.6.3 (Java 8) · **Objetivo:** API local `127.0.0.1:5080`
**Plan:** `carga-api.jmx` · **Muestras por corrida:** usuarios × 10 iteraciones × 2 peticiones (POST /login + GET /viajes)

## 1. Plan de ejecución

- Thread Group parametrizado: `${__P(usuarios)}` hilos, ramp-up 10–15 s, 10 iteraciones por hilo.
- `POST /login` con JSON de demostración (`admin`), aserción de código 200 y extracción del token (post-procesador JSR223/Groovy; el JSON Extractor `$.token` falló con *"json can not be null or empty"* aunque el body existía — desviación del plan original registrada aquí).
- `GET /viajes` con header `Authorization: Bearer ${token}` y aserción de código 200.
- Resultados en CSV (`.jtl`), logs `jmeter-<n>.log`. Solo se usa la API propia con datos ficticios.

## 2. Métricas por corrida

| Usuarios hilos | Muestras | Errores | p50 | **p95** | p99 | Máx | Throughput | Duración |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 5 | 100 | 0 (0%) | 4 ms | **5 ms** | 11 ms | 42 ms | 12.5 req/s | 8.0 s |
| 10 | 200 | 0 (0%) | 4 ms | **6 ms** | 7 ms | 34 ms | 22.2 req/s | 9.0 s |
| 20 | 400 | 0 (0%) | 4 ms | **6 ms** | 9 ms | 38 ms | 42.1 req/s | 9.5 s |
| 50 | 1000 | 0 (0%) | 4 ms | **6 ms** | 8 ms | 58 ms | 69.1 req/s | 14.5 s |
| 100 | 2000 | 0 (0%) | 4 ms | **8 ms** | 18 ms | 399 ms | 135.0 req/s | 14.8 s |
| **200** | 4000 | **14 (0.35%)** | 681 ms | **1714 ms** | 2626 ms | 10 002 ms | 135.2 req/s | 29.6 s |

Desglose por endpoint (promedio): login 4.9–6.1 ms y /viajes 3.3–4.7 ms hasta 100 usuarios; a 200 usuarios suben a 727 ms y 702 ms respectivamente.

## 3. Límite encontrado

- **Hasta 100 usuarios el sistema es estable:** 0% de errores, p95 ≤ 8 ms y el throughput escala de forma lineal (12 → 135 req/s).
- **A 200 usuarios se satura:** el throughput se estanca en ~135 req/s (el mismo que a 100), la cola de solicitudes hace explotar la latencia (p50 de 4 ms a 681 ms) y aparecen **14 errores (0.35%)**:
  - 5 `SocketTimeoutException` en POST /login (timeout de 10 s configurado),
  - 4 `SocketTimeoutException` en GET /viajes,
  - 5 × HTTP 401 en GET /viajes (secundario: cuando el login agota el timeout, el token extraído queda `SIN_TOKEN` y la petición siguiente falla la aserción).
- **Interpretación:** el punto de saturación está entre **100 y 200 hilos concurrentes**; el techo real de la API es ≈ **135 solicitudes/segundo**. Más allá, el cuello de botella (atención de Kestrel/SQLite en una máquina local) encola las peticiones y activa los timeouts del cliente. El requisito práctico del sistema (pocos usuarios locales) queda cubierto con amplio margen.

## 4. Condiciones de la prueba

Equipo: Windows local, API y JMeter en la misma máquina, base SQLite de demostración con 1 bus, 1 ruta y 1 viaje. Los `.jtl` y logs de esta carpeta son la evidencia cruda de cada corrida.
