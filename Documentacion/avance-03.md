# Avance 3 - pruebas y calidad
Avance objetivo: 75% (estimación, no medición). Se conservan las funciones del avance 2.

## Unidad 1 - estrategia
Pruebas basadas en riesgos: priorizar ventas duplicadas, acceso sin autorización y persistencia. Después evaluar catálogo y experiencia del vendedor. Estimación: diseño 2 h, automatización 4 h, rendimiento y seguridad 3 h, usabilidad 2 h, análisis 2 h. Ajustar con tiempos reales.

| Caso | Técnica | Entrada | Esperado |
|---|---|---|---|
| CP01 | Valor límite | capacidad 0,1,80,81 | rechazar, aceptar, aceptar, rechazar |
| CP02 | Equivalencia | DNI de 3 u 8 dígitos | rechazar / aceptar si nombre válido |
| CP03 | Tabla de decisión | asiento válido y libre | venta aceptada si viaje futuro y pasajero existe |
| CP04 | Tabla de decisión | asiento ocupado | venta rechazada |
| CP05 | Equivalencia | token ausente | HTTP 401 |
| CP06 | Rendimiento | consultas concurrentes autenticadas | medir p95, errores y solicitudes/s |
| CP07 | Usabilidad | registrar y cancelar venta | completar sin ayuda y medir tiempo |

## Unidad 2 - automatización
CatalogoMockTests usa AAA, Setup y Verify. Stub: devuelve datos predefinidos; mock: verifica interacciones; fake: implementación funcional simplificada (por ejemplo repositorio en memoria). SQLite temporal es integración, no mock. ReservaTests prueba reglas puras. Ejecutar `dotnet test Pasajes.Tests`.

## Unidad 3 - rendimiento y seguridad
Ver Pruebas/JMeter y Pruebas/Seguridad. No hay resultados medidos todavía.

## Unidad 4 - usabilidad
Evaluar visibilidad del estado, lenguaje familiar, control del usuario, consistencia, prevención de errores, reconocimiento, flexibilidad, diseño minimalista, recuperación de errores y ayuda. Registrar hallazgos observados. Pedir a usuarios de prueba registrar un pasajero, vender y cancelar; registrar éxito, tiempo y dificultades. CSAT: respuestas 4 o 5 en escala de 1 a 5 / respuestas totales * 100. No inventar respuestas.

## Unidad 5 - TDD
Ver Pruebas/TDD. La implementación y pruebas entregadas no acreditan por sí solas un ciclo histórico red-green-refactor.

## Unidad 6 - riesgos y cobertura
Probabilidad e impacto estimados de 1 a 3.
| Riesgo | P | I | P*I | Mitigación |
|---|---:|---:|---:|---|
| Doble venta | 3 | 3 | 9 | índice único y prueba de integración |
| Acceso sin permiso | 2 | 3 | 6 | autorización y pruebas HTTP |
| Pérdida de datos | 2 | 3 | 6 | respaldo SQLite |
| Error de selección | 2 | 2 | 4 | evaluación de interfaz |

Informe para stakeholders: pruebas diseñadas y pendientes de ejecución; no hay porcentaje de cobertura verificado. Revisar reporte Cobertura XML: line-rate y branch-rate, archivos sin cobertura y ramas de error. Priorizar API y UI no cubiertas por pruebas unitarias.

Registro de defectos: completar ID, descripción, reproducción, esperado, obtenido, severidad, prioridad, estado y evidencia tras ejecutar. Riesgo conocido: las sesiones no expiran en el avance actual; revisar antes de uso real. No afirmar que fue corregido.

## Unidad 7 - CI y causa raíz
El pipeline restaura, compila, prueba y guarda TRX y Cobertura XML. Revisar duración y resultados en Actions. Para causa raíz seleccionar un fallo reproducido, investigar causas con 5 porqués, corregir, volver a ejecutar y guardar evidencia. No hay ejecución verificada aún.
