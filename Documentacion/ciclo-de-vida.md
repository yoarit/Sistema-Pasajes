# Unidad 5 — Ciclo de vida, enfoque ágil y TDD

## 1. Enfoque de ciclo de vida del proyecto

El proyecto sigue un **ciclo de vida incremental-iterativo**, organizado en tres avances funcionales, cada uno con planificación, construcción, pruebas y una entrega que agrega valor sobre la anterior:

| Incremento | Qué entrega | Pruebas que entran en ese incremento |
|---|---|---|
| **Avance 1** — catálogo | Buses y rutas con SQLite e interfaz | Casos manuales CP01-CP06 (`avance-01.md`) + primeras unitarias (`CatalogoTests`, `ReservaTests`) |
| **Avance 2** — operaciones | Login con dos roles, viajes, pasajeros, venta, cancelación e historial | Integración SQLite (`VentasTests`), mocks con Moq (`CatalogoMockTests`), 2 ciclos de TDD para reglas nuevas |
| **Avance 3** — calidad | Estrategia formal, carga, seguridad, usabilidad, cobertura y CI/CD | JMeter, verificación de seguridad, evaluación heurística, cobertura y pipeline `ci1` |

**En qué momento entran las pruebas:** no se dejan para el final. La secuencia es:

1. **Durante la codificación de cada regla → TDD** (rojo-verde-refactor): la prueba nace antes que el código (ciclos 1 y 2, sección 2).
2. **Al integrar cada incremento → pruebas de integración** con SQLite temporal (ventas, cancelación, precios) y mocks para aislar persistencia.
3. **Al cierre de cada incremento → verificación manual** contra la lista de casos (`avance-01.md`, `avance-02.md`).
4. **En el incremento de calidad (avance 3) → pruebas no funcionales**: carga (JMeter), seguridad, usabilidad y métricas de cobertura; el pipeline de CI/CD ejecuta las unitarias en **cada push** desde entonces, de modo que las pruebas protegen el código de forma continua.

El enfoque es ágil en el sentido de que prioriza por riesgo (matriz de riesgos del avance 3), entrega software funcional en cada incremento y usa el feedback de las pruebas para decidir el siguiente trabajo (p. ej., los hallazgos de carga/seguridad generan los defectos DEF-001 a DEF-004 con su prioridad).

## 2. TDD: ciclo red-green-refactor evidenciado

Dos ciclos completos, cada uno con tres commits separados en la rama `main` (evidencia en `calificacion-8-avance2.md`):

### Ciclo 1 — asiento ocupado fuera de rango (`Reserva.Disponibles`)

| Paso | Commit | Qué pasó |
|---|---|---|
| 🔴 Rojo | `d1a8107` — *test: asiento ocupado fuera de rango falla* | El test `OcupadoFueraDeRango` (ocupados `0` y `99`) **falla**: `Disponibles` no validaba el rango |
| 🟢 Verde | `1b5144d` — *feat: validar rango de asientos ocupados* | Código mínimo: `ocupados.Any(a => a < 1 || a > capacidad)` → el test pasa |
| 🔵 Refactor | `2877b7e` — *refactor: extraer validacion de asientos en Reserva* | Se extraen `ValidarCapacidad` y `ValidarAsientosOcupados` sin cambiar comportamiento (25 pruebas siguen en verde) |

### Ciclo 2 — formato de placa (`Catalogo.GuardarBus`)

| Paso | Commit | Qué pasó |
|---|---|---|
| 🔴 Rojo | `1136187` — *test: placa mal formada falla* | `PlacaMalFormada` con `"123"`, `"abc123"`, `"A-1"` **falla**: se aceptaba cualquier string |
| 🟢 Verde | `1e59787` — *feat: validar formato de placa ABC-123* | Regex `^[A-Z]{3}-\d{3}$` tras trim/ToUpper → los tres casos pasan |
| 🔵 Refactor | `b687c52` — *refactor: extraer regex de formato de placa* | Regex a campo compilado `FormatoPlaca` (28 pruebas en verde) |

**Cómo se conecta con el proceso:** ambos ciclos ocurrieron al **agregar una regla nueva** dentro de un incremento (avance 2), es decir, TDD dentro de la fase de construcción de cada iteración — no como ejercicio aislado. Los tests con casos límite que quedaron (`CapacidadInvalida` con 0 y 81, `PrecioInvalido`, `DniInvalido`) son el legado de esos ciclos y siguen protegiendo el código en el pipeline.

## 3. Evidencias

- Commits con enlaces: `Documentacion/calificacion-8-avance2.md` (sección 4).
- Pruebas resultantes: `Pasajes.Tests/` (28 en verde, `dotnet test`).
- Pipeline que las ejecuta en cada push: `.github/workflows/ci1.yml`.
