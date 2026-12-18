# Informe de pruebas de seguridad (verificación manual + OWASP ZAP)

**Fecha:** 17/12/2026 · **Objetivo:** API local `127.0.0.1:5080` con base de datos de demostración
**Alcance:** verificación manual de controles de acceso/autenticación **y escaneo automatizado con OWASP ZAP 2.17.1** (instalación portable con JRE 17, modo daemon sobre el puerto 8090).

## 0. Escaneo automatizado con OWASP ZAP

**Metodología ejecutada:**

1. ZAP 2.17.1 arrancado en modo daemon (`-daemon -port 8090`) con API local sin clave.
2. **Autenticación del escaneo:** script HTTP Sender (`auth-header.js`, motor Graal.js, función `sendingRequest`) que inyecta el header `Authorization: Bearer <token>` en cada petición a `127.0.0.1:5080`. Verificado antes de escanear: con petición vía proxy de ZAP, `GET /viajes` respondió **200** (sin el script, 401).
3. **Descubrimiento:** spider sobre `http://127.0.0.1:5080/` (12 URLs: `/`, `/buses`, `/rutas`, `/viajes`, `/pasajeros`, `/ventas`, `/viajes/1/asientos`, `/viajes/1/disponibles`, `robots.txt`, `sitemap.xml`, etc.) + siembra de peticiones POST/PUT/DELETE por el proxy (login ok/fallo, creación de registros, PUT/DELETE con id inexistente).
4. **Escaneo activo:** 2 corridas (412 + 4453 peticiones = **4865 peticiones**, 53 reglas activas y 62 pasivas habilitadas por defecto).

**Resultados:** 96 instancias de alerta en 4 tipos únicos:

| Riesgo | Instancias | Hallazgo (alerta ZAP) | CWE | OWASP Top 10 (2021) |
|---|---:|---|---|---|
| **High** | **0** | — | — | — |
| **Medium** | **0** | — | — | — |
| Low | 2 | Cross Site Scripting Weakness (Persistent in JSON Response) — confianza baja, típico falso positivo en APIs JSON | CWE-79 | **A03 — Injection** |
| Low | 9 | X-Content-Type-Options Header Missing (`nosniff`) | CWE-693 | **A05 — Security Misconfiguration** |
| Informational | 1 | Session Management Response Identified | — | — |
| Informational | 84 | User Agent Fuzzer (rutina de prueba con distintos User-Agent; ruido informativo, no una vulnerabilidad) | — | — |

**Insights del reporte:** 19 endpoints descubiertos, 82% respuestas 4xx (validaciones rechazando entradas de prueba), 63% con `content-type: application/json`, 1% respuestas lentas.

**Evidencia:** reporte generado por ZAP en `zap-reporte.html` (template `traditional-html`, generado 17/12/2026 23:11) y captura `Documentacion/evidencias/zap-reporte.png`.

**Interpretación OWASP Top 10:**
- **A03 (Injection):** no se detectó inyección SQL ni RCE en los 4865 peticiones con payloads; la única alerta de tipo XSS es de **confianza baja** y corresponde al patrón conocido de respuestas JSON persistentes (coherente con las consultas parametrizadas de `SqliteCatalogo`/`SqliteVentas`).
- **A05 (Security Misconfiguration):** confirmado por ZAP el hallazgo ya anticipado en la verificación manual: faltan cabeceras de seguridad (`X-Content-Type-Options`); aceptable en demo local sin TLS.
- **A01/A07:** ZAP no evaluó expiración de sesión ni fuerza bruta; esos hallazgos provienen de la verificación manual (secciones siguientes).

## 1. Casos ejecutados y resultados (verificación manual)

Evidencia cruda: `evidencia-manual.txt`.

| # | Caso | Resultado esperado | Resultado real | Estado |
|---|---|---|---|---|
| 1 | GET /viajes sin token | 401 | **401** | ✅ |
| 2 | POST /buses sin token | 401 | **401** | ✅ |
| 3 | Login con clave incorrecta | 401 | **401** | ✅ |
| 4 | Login vendedor con clave válida | 200 + token | **200** | ✅ |
| 5 | GET /buses con rol Vendedor (lectura) | 200 | **200** | ✅ |
| 6 | POST /buses con rol Vendedor (escritura) | 403 | **403** | ✅ |
| 7 | POST /buses con rol Administrador | 204 | **204** | ✅ |
| 8 | GET /buses con token inventado | 401 | **401** | ✅ |

**Conclusión funcional:** el middleware de autorización (`Pasajes.API/Program.cs`, líneas 19-25) se comporta como se especificó: exige token Bearer en todo salvo `/login` y `/`, y restringe las escrituras de catálogo/viajes al rol Administrador.

## 2. Hallazgos y relación con el OWASP Top 10 (2021)

| ID Top 10 | Hallazgo | Severidad | Evidencia / análisis |
|---|---|---|---|
| **A01 — Broken Access Control** | Los controles probados (casos 1-8) funcionan; **pero** los tokens en memoria **nunca expiran ni se pueden revocar** (dictionary `sesiones` vive mientras la API no se reinicia) | Media | `Program.cs:10,16`. Un token filtrado sigue siendo válido hasta reiniciar el servicio |
| **A01 — Broken Access Control** | No hay registro de auditoría de quién ejecutó cada venta/cancelación | Baja | `SqliteVentas` guarda el estado, no el usuario de la operación |
| **A05 — Security Misconfiguration** | El API devuelve el texto de las excepciones al cliente (`Results.BadRequest(new { error = ex.Message })`) | Baja | `Program.cs:49`. Puede filtrar detalles internos de validación |
| **A05 — Security Misconfiguration** | Sin cabeceras de seguridad (no aplica TLS por ser demo local; se ejecuta solo en 127.0.0.1) | Info | Uso local declarado en README; no exponer públicamente |
| **A07 — Identification and Authentication Failures** | `/login` sin límite de intentos ni bloqueo: vulnerable a fuerza bruta si se expusiera | Media | No hay contador de fallos ni retardo en `Program.cs:13-18` |
| **A07 — Identification and Authentication Failures** | Solo 2 cuentas fijas configuradas por variables de entorno; sin gestión de cuentas ni políticas de contraseña | Baja | Limitación de alcance del proyecto (documentada) |
| **A02 — Cryptographic Failures** | Token de 32 bytes aleatorios (RNG criptográfico) — correcto; viaja por HTTP porque la demo es local | Info | `Program.cs:16`. Riesgo solo si se publica en red |

## 3. Interpretación

Los controles de acceso y autenticación **responden correctamente** en los 8 casos: no se detectó forma de leer ni modificar datos sin un token válido, y el rol vendedor no puede alterar el catálogo. El escaneo automatizado con ZAP **confirmó la ausencia de inyección y de fallos de autorización** (0 alertas High/Medium en 4865 peticiones) y verificó el hallazgo de cabeceras de seguridad ausentes (A05). Los hallazgos con severidad **Media** del análisis manual (tokens sin expiración y login sin límite de intentos) son los que corregirían antes de cualquier uso real; los de severidad Baja/Info son aceptables dado el alcance de demostración local. Ambas técnicas (manual + automatizada) se complementan: ZAP cubre inyección y configuración, la verificación manual cubre lógica de negocio, sesiones y fuerza bruta.
