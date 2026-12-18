# Avance 3 — pruebas y calidad (informe por unidades)

**Proyecto:** Sistema-Pasajes (C# WinForms + Minimal API + SQLite) · **Integrantes:** Miguel Fuentes Choque, Julio Arística
**Fecha:** 17/12/2026 · **Estado:** avance objetivo 75% — todas las secciones con resultados ejecutados (excepto SUS/CSAT con usuarios y ZAP, ver notas)

---

## Unidad 1 — Estrategia, planificación y casos de prueba

**Estrategia elegida: basada en riesgos, justificada.** Los riesgos con mayor probabilidad×impacto de la matriz (doble venta 9, acceso sin permiso 6, pérdida de datos 6) definieron el orden: primero proteger ventas y autorización, después catálogo y experiencia del vendedor. Coherente con un sistema transaccional pequeño donde el daño principal es cobrar mal o dejar entrar a quien no debe.

**Plan y estimación:** diseño 2 h · automatización 4 h · rendimiento y seguridad 3 h · usabilidad 2 h · análisis 2 h (13 h totales, ajustados con los tiempos reales al cerrar el avance).

**Casos de prueba** con técnicas de partición:

| Caso | Técnica | Entrada | Esperado | Resultado real |
|---|---|---|---|---|
| CP01 | Valor límite | capacidad 0, 1, 80, 81 | rechazar, aceptar, aceptar, rechazar | ✅ `ReservaTests.CapacidadInvalida` (0, 81) + `CatalogoMockTests` (1, 80) en verde |
| CP02 | Equivalencia | DNI de 3 u 8 dígitos | rechazar / aceptar | ✅ `VentasTests.DniInvalido` en verde |
| CP03 | Tabla de decisión | asiento libre + viaje futuro + pasajero existe | venta aceptada | ✅ `VentasTests.VentaUsaPrecioDeRuta` en verde |
| CP04 | Tabla de decisión | asiento ocupado | venta rechazada | ✅ `VentasTests.NoPermiteAsientoDuplicado` en verde |
| CP05 | Equivalencia | token ausente / inventado | HTTP 401 | ✅ verificación manual: 401 en los 3 casos (`Pruebas/Seguridad/evidencia-manual.txt`) |
| CP06 | Rendimiento | consultas concurrentes autenticadas | medir p95, errores y req/s | ✅ 6 corridas JMeter, p95 y límite en `Pruebas/JMeter/resultados.md` |
| CP07 | Usabilidad | registrar y cancelar venta | completar sin ayuda y medir tiempo | ✅ walkthrough cognitivo: tarea completa sin ayuda, 2 fricciones menores (`Documentacion/usabilidad.md`) |

**Cobertura de los cuatro enfoques:** funcional (CP01-CP05 + 28 pruebas), rendimiento (CP06), seguridad (CP05 + informe), usabilidad (CP07).

📄 Detalle: `Documentacion/causa-raiz-y-metricas.md`, `Pruebas/JMeter/resultados.md`, `Documentacion/usabilidad.md`

---

## Unidad 2 — Automatización y mocks

- **28 ejecuciones xUnit** en `Pasajes.Tests` (`dotnet test`: 28/28 en verde, suite de 359 ms), estructura Arrange-Act-Assert, casos válidos, de límite e inválidos.
- **Mocks con Moq:** `CatalogoMockTests` aísla `ICatalogo` con `Setup` + `Verify` (`Times.Never` para placas mal formadas, `Times.Once` para válidas).
- **Diferencia stub / mock / fake:**
  - *Stub*: solo devuelve datos predefinidos (`Setup(...).Returns(...)`) — no verifica nada.
  - *Mock*: además **verifica interacciones** (`Verify`): qué método se llamó, cuántas veces o si nunca debió llamarse.
  - *Fake*: implementación funcional simplificada pero real (p. ej. repositorio en memoria) que reemplaza la dependencia de verdad.
  - En este proyecto usamos **mocks** porque nos importa que la validación corte el flujo antes de tocar la persistencia; el SQLite temporal de `VentasTests` es **integración**, no mock.

📄 Detalle: `Documentacion/calificacion-8-avance2.md` (secciones 1 y 5)

**Evidencia (Figura 1):** código de `CatalogoMockTests.cs` con `Setup` y `Verify` (`Times.Once` / `Times.Never`):

![Figura 1 - CatalogoMockTests con Setup y Verify](evidencias/mocks-codigo.png)

---

## Unidad 3 — Rendimiento y seguridad

### Rendimiento — JMeter (ejecutado)

Plan `Pruebas/JMeter/carga-api.jmx` (login + /viajes con token), 6 corridas:

| Usuarios | Muestras | Errores | p95 | Throughput |
|---:|---:|---:|---:|---:|
| 5 / 10 / 20 / 50 | 100-1000 | 0% | 5-6 ms | 12 → 69 req/s |
| 100 | 2000 | 0% | 8 ms | 135 req/s |
| **200** | 4000 | **0.35% (14)** | **1714 ms** | 135 req/s (estancado) |

**Límite encontrado:** saturación entre 100 y 200 hilos; techo ≈ 135 req/s. Desviación registrada: el JSON Extractor `$.token` falló (*"json can not be null or empty"*) y se reemplazó por extracción JSR223/Groovy.

**Evidencia (Figura 2):** latencia p95 y porcentaje de error por corrida:

![Figura 2 - Latencia p95 por usuarios](evidencias/grafica-p95.png)

📄 Detalle y evidencia (.jtl y logs): `Pruebas/JMeter/resultados.md`

### Seguridad (verificación manual ejecutada; ZAP omitido por decisión del equipo)

8 casos: sin token → 401 (lectura y escritura), clave incorrecta → 401, vendedor escribe catálogo → **403**, vendedor lee → 200, admin escribe → 204, token inventado → 401. **8/8 conformes.**

Hallazgos vs **OWASP Top 10**: A01 tokens sin expiración ni revocación (Media), A01 sin auditoría de quién vendió/canceló (Baja), A05 excepciones crudas al cliente (Baja), A07 login sin límite de intentos (Media), A02/A05 riesgos solo si se publicara en red (Info).

📄 Detalle: `Pruebas/Seguridad/informe.md` · Evidencia: `Pruebas/Seguridad/evidencia-manual.txt`

---

## Unidad 4 — Usabilidad y UX

- **Heurísticas de Nielsen:** evaluación experta completa → **8 hallazgos, todos de severidad 1** (cosmético/menor), 0 críticos, 2 heurísticas sin hallazgos.
- **Técnica adicional:** walkthrough cognitivo de "vender un pasajero nuevo" (8 pasos) → tarea completable sin ayuda; fricciones: volver a la pestaña Venta tras registrar y el nombre ambiguo de "Ver asientos".
- **Métricas:** instrumento de CSAT y SUS con fórmulas correctas listo para aplicación (CSAT = (4-5)/total × 100; SUS = (Σ impares − 10 + 50 − Σ pares) × 2.5, umbral 68). **Recolección con usuarios reales pendiente — no se inventan respuestas.**
- **Mejoras aplicadas:** paleta rebajada (sin blancos intensos), código de color por función (azul/rojo), errores en línea en el login, placeholders, botón "Cerrar sesión", selector de fecha al tema, botones destructivos en rojo.

📄 Detalle: `Documentacion/usabilidad.md`

---

## Unidad 5 — Ciclo de vida, procesos ágiles y TDD

- **Ciclo de vida incremental-iterativo** en tres avances; las pruebas entran: TDD al codificar cada regla → integración SQLite al cerrar cada incremento → no funcionales en el avance de calidad → CI/CD continuo desde el avance 2 (protege cada push).
- **TDD evidenciado con 2 ciclos completos** (rojo → verde → refactor, 3 commits cada uno):
  - Ciclo 1 `Reserva.Disponibles`: `d1a8107` → `1b5144d` → `2877b7e`
  - Ciclo 2 formato de placa: `1136187` → `1e59787` → `b687c52`
- **Pruebas unitarias con casos límite:** capacidad 0/1/80/81, precios 0/10000.01/1.001, DNI corto, asiento fuera de rango.

📄 Detalle: `Documentacion/ciclo-de-vida.md` · Commits: `Documentacion/calificacion-8-avance2.md`

**Evidencia (Figura 3):** historial de commits del ciclo TDD (rojo `1136187` → verde `1e59787` → refactor `b687c52`, pipeline en verde 1/1):

![Figura 3 - Commits del ciclo TDD](evidencias/commits-tdd.png)

---

## Unidad 6 — Planificación, riesgos, cobertura y defectos

Los cuatro elementos:

1. **Matriz de riesgos** (probabilidad e impacto 1-3): doble venta 3×3=9, acceso sin permiso 2×3=6, pérdida de datos 2×3=6, error de selección 2×2=4 — con mitigaciones y verificación posterior.
2. **Informe de estado para stakeholders:** 28 pruebas unitarias en verde, cobertura 95.69%/87.14%, carga estable ≤100 usuarios, seguridad 8/8 casos conformes; pendientes: SUS con usuarios, ZAP, corrección de 6 defectos abiertos.
3. **Cobertura con análisis de lo no cubierto:** 95.69% líneas (89/93), 87.14% ramas (61/70). **Sin cubrir:** `SqliteCatalogo.EliminarRuta:40` y `Catalogo.EliminarRuta:31` (ninguna prueba elimina rutas) y los records `Acceso`/`Cuenta` (DTOs sin lógica usados solo por la API). Además la capa API/UI no tiene cobertura automática — se cubre con integración, manual y carga.
4. **Defectos con severidad y prioridad:** 8 registrados — 2 cerrados por TDD (DEF-007 asiento fuera de rango, DEF-008 placa sin formato) y 6 abiertos (3 Altos: tokens sin expiración, login sin límite, saturación a 200 usuarios).

📄 Detalle: `Documentacion/defectos.md`, `Documentacion/causa-raiz-y-metricas.md`

**Evidencia (Figura 4):** reporte de cobertura (ReportGenerator): 95.6% de líneas, 87.1% de ramas y el desglose por clase que expone las clases sin lógica (`Acceso`, `Cuenta`):

![Figura 4 - Reporte de cobertura](evidencias/cobertura.png)

---

## Unidad 7 — Causa raíz, CI/CD y métricas

1. **Causa raíz (5 porqués)** del fallo de carga a 200 usuarios: 401 → token `SIN_TOKEN` → login con timeout → cola saturada (p50 681 ms) → techo de ~135 req/s → **handlers síncronos que bloquean hilos del thread pool con I/O a SQLite, sin requisito de rendimiento que lo desafiara**. Los 401 son síntoma en cascada, no causa. Mejora propuesta: endpoints asíncronos + repetir la corrida.
2. **Pipeline CI/CD** (`.github/workflows/ci1.yml`): restaura → compila → ejecuta 28 pruebas → genera cobertura (ReportGenerator) → publica artefacto. **Evidencia de ejecución exitosa:** run #8, estado *Success*, commit `b687c52` en `main`, 15/12/2026 — https://github.com/yoarit/Sistema-Pasajes/actions/runs/49438788317
3. **Lectura de métricas del pipeline:** duración total **59 s** (feedback rápido), 28/28 pruebas (100%), cobertura 95.69%/87.14% con análisis de las 4 líneas faltantes, artefacto `reporte-cobertura` de 185 KB, 1 anotación de deuda (acciones con Node.js 20 deprecado → migrar a versiones con Node 24).

📄 Detalle: `Documentacion/causa-raiz-y-metricas.md`

**Evidencia (Figura 5):** ejecución #8 del pipeline en GitHub Actions: estado *Success*, duración 59 s, artefacto `reporte-cobertura` (185 KB) y la anotación de deuda de Node.js 20:

![Figura 5 - Pipeline ci1, run 8 exitoso](evidencias/acciones-run8.png)

---

## Coherencia, conclusiones y reflexión global

Todas las secciones evalúan el **mismo sistema** y sus resultados se encadenan: la matriz de riesgos eligió qué probar → las unitarias y el TDD cubrieron esos riesgos → la carga halló el techo de rendimiento que se convirtió en DEF-003 y en el análisis de causa raíz → la seguridad confirmó los controles y dejó DEF-001/DEF-002 → la usabilidad ajustó la interfaz → los defectos y la cobertura cierran el estado para stakeholders.

**Conclusiones:** el sistema es sólido en su alcance local (28/28, 95.69%, carga estable ≤100 usuarios, 8/8 seguridad); el techo está en lo no funcional (sincronía, sesiones sin expiración, login sin límite); la cobertura alta no implica que API/UI estén automatizadas.

**Reflexión:** cobertura ≠ calidad completa; un síntoma (401) puede esconder otra causa (timeout); documentar la intención no acredita el resultado — se priorizó ejecutar y medir antes que afirmar, y no se inventaron datos (SUS/CSAT y ZAP quedaron como pendientes explícitos).

**Mejoras previstas:** handlers asíncronos, expiración de token y límite de intentos, ZAP, SUS/CSAT con usuarios, unificar nombres de botones, actualizar acciones del pipeline.

📄 Detalle: `Documentacion/conclusiones.md`

---

## Formato, orden, redacción y entrega

- Informe con el **formato único por unidades** (U1 → U7 → coherencia → formato), secciones completas y en el orden solicitado.
- **Evidencias rotuladas** por archivo: `resultados-*.jtl` y `jmeter-*.log` (JMeter), `evidencia-manual.txt` (seguridad), `TestResults/**/coverage.cobertura.xml` y `coverage-report/` (cobertura), commits de GitHub (TDD), run #8 (pipeline) y los documentos de detalle por unidad.
- **Figuras incluidas en este informe** (archivos en `Documentacion/evidencias/`): Figura 1 mocks con `Setup`/`Verify`, Figura 2 gráfica de p95 por corrida, Figura 3 commits del ciclo TDD, Figura 4 reporte de cobertura, Figura 5 pipeline exitoso.
- **Pendiente de entrega:** el cuestionario SUS/CSAT aplicado a usuarios reales (instrumento listo en `Documentacion/usabilidad.md`) y las capturas adicionales marcadas en `calificacion-8-avance2.md`.
