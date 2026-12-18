# Unidad 6 — Registro de defectos

**Proyecto:** Sistema-Pasajes · **Fecha de corte:** 17/12/2026 · **Herramienta:** registro en repositorio (sin gestor externo)
**Severidad:** Crítica/Alta/Media/Baja (impacto en el usuario) · **Prioridad:** Alta/Media/Baja (orden de corrección)

| ID | Descripción | Reproducción | Esperado | Obtenido | Sev. | Prior. | Estado | Evidencia |
|---|---|---|---|---|---|---|---|---|
| DEF-001 | El token de sesión no expira ni se puede revocar; vive hasta reiniciar la API | Iniciar sesión, esperar horas/días sin reiniciar la API; el token sigue válido | Expiración (p. ej. 30 min) y/o revocación al cerrar sesión | El token sigue autenticando indefinidamente | **Alta** | **Alta** | Abierto | `Program.cs:10,16`; informe de seguridad `Pruebas/Seguridad/informe.md` (A01) |
| DEF-002 | `/login` sin límite de intentos ni bloqueo (fuerza bruta) | Automatizar envíos de claves incorrectas contra `/login` | Bloqueo o retardo tras N fallos | Respuesta 401 ilimitada, sin freno | **Alta** | Media | Abierto | `Program.cs:13-18`; `Pruebas/Seguridad/informe.md` (A07) |
| DEF-003 | La API satura entre 100 y 200 usuarios concurrentes: timeouts y latencia p50 de 4 ms a 681 ms | JMeter con 200 hilos (`Pruebas/JMeter/resultados-200.jtl`) | Atender 200 hilos sin errores y p95 < 1 s | 14 errores (0.35%), p95 1714 ms, throughput estancado en ~135 req/s | **Alta** | Media | Abierto | `Pruebas/JMeter/resultados.md`; causa raíz en `Documentacion/causa-raiz-y-metricas.md` |
| DEF-004 | Los mensajes crudos de las excepciones se devuelven al cliente (`error = ex.Message`) | Enviar un dato inválido y leer el cuerpo de la respuesta 400 | Mensaje de usuario genérico + detalle solo en log | Texto interno de validación expuesto | Baja | Media | Abierto | `Program.cs:49`; `Pruebas/Seguridad/informe.md` (A05) |
| DEF-005 | El DNI acepta escribir menos de 8 dígitos y el error recién aparece al guardar | Pestaña Pasajeros: DNI "123" + nombre → Registrar | Validación temprana o campo con formato | Se habilita el botón y el rechazo llega después (Mensaje de la API) | Baja | Baja | Abierto | `Operaciones.cs` (TextBox DNI `MaxLength=8` sin mínima); prueba `VentasTests.DniInvalido` |
| DEF-006 | Inconsistencia de nombres: "Guardar" (catálogo), "Registrar" (pasajeros/viajes), "Vender" (ventas) | Recorrer las pestañas | Mismo nombre para la misma acción | Tres nombres para "guardar un registro" | Baja | Baja | Abierto | Evaluación heurística, `Documentacion/usabilidad.md` (heurística 4) |
| DEF-007 | Un asiento ocupado fuera del rango `[1, capacidad]` se ignoraba en silencio (el bus parecía más libre) | Llamar `Reserva.Disponibles` con ocupados `0` y `99` | `ArgumentException` | Se aceptaba y excluía sin avisar | **Alta** | Alta | **Cerrado** (ciclo TDD 1) | Commits `d1a8107` (rojo) → `1b5144d` (verde) → `2877b7e` (refactor); test `OcupadoFueraDeRango` |
| DEF-008 | Cualquier texto se aceptaba como placa de bus (sin formato ABC-123) | Guardar bus con placa `"123"` o `"abc123"` | Rechazo por formato | Se guardaba cualquier string no vacío | Media | Alta | **Cerrado** (ciclo TDD 2) | Commits `1136187` → `1e59787` → `b687c52`; test `PlacaMalFormada` |

## Resumen

- **Total:** 8 defectos — 2 cerrados (corregidos mediante TDD con sus commits), 6 abiertos.
- **Abiertos por severidad:** 3 Altos (DEF-001, DEF-002, DEF-003), 1 Bajo+medios operativos (DEF-004), 2 Bajos (DEF-005, DEF-006).
- **Patrón:** los tres de severidad Alta corresponden a los riesgos más altos de la matriz (sesiones, autenticación y rendimiento) — coherencia entre la matriz de riesgos (`avance-03.md`) y lo encontrado en pruebas.
- **Decisión de alcance:** al ser una demo local sin despliegue público, DEF-001/DEF-002/DEF-004 quedan registrados con corrección comprometida *antes de cualquier uso real*, no para esta entrega.
