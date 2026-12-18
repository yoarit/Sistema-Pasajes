# Unidad 4 — Evaluación de usabilidad (heurísticas de Nielsen + walkthrough cognitivo)

**Sistema evaluado:** Pasajes.Desktop (interfaz oscura actual, post-mejoras) · **Fecha:** 17/12/2026
**Técnicas aplicadas:** (1) evaluación heurística experta con las 10 heurísticas de Nielsen y (2) walkthrough cognitivo de la tarea principal. Los hallazgos dieron lugar a mejoras ya implementadas (sección 4).

## 1. Evaluación heurística (Nielsen)

Escala de severidad: 0 sin problema · 1 cosmético · 2 menor · 3 mayor · 4 catástrofe.

| # | Heurística | Observación en el sistema | Sev. |
|---|---|---|---:|
| 1 | Visibilidad del estado del sistema | Barra de estado con mensajes ("Datos actualizados", "Editando registro N"), botones deshabilitados durante una operación y texto "Ingresando..." en el login. **Falta:** indicador de carga mientras la API responde (el usuario solo ve el botón inerte). | 1 |
| 2 | Coincidencia con el mundo real | Español coherente, placa ABC-123, precios en S/, fechas locales, nombres "Origen/Destino". Sin problemas. | 0 |
| 3 | Control y libertad del usuario | "Nuevo" limpia el formulario, las acciones destructivas piden confirmación, se puede cerrar sesión y volver. **Falta:** no hay deshacer para eliminar un registro. | 1 |
| 4 | Consistencia y estándares | Barra de herramientas y grillas iguales en todas las pestañas. **Inconsistencia:** el mismo acto se llama "Guardar" (catálogo), "Registrar" (pasajeros/viajes) y "Vender" (ventas). | 1 |
| 5 | Prevención de errores | `NumericUpDown` limita capacidad 1-80 y precio ≥ 0; DNI limitado a 8 dígitos; confirmación en Eliminar/Cancelar/Vender. **Falta:** el DNI acepta menos de 8 dígitos y el error recién aparece al guardar. | 1 |
| 6 | Reconocer en vez de recordar | Grillas con los datos a la vista, listas desplegables de viajes/pasajeros, precio visible al elegir viaje, asientos libres calculados. Sin problemas. | 0 |
| 7 | Flexibilidad y eficiencia de uso | Doble clic para editar un registro (atajo para usuario repetitivo) y Enter en el login envía el formulario. **Falta:** ningún atajo de teclado para las acciones frecuentes. | 1 |
| 8 | Estética y diseño minimalista | Tras la rediseñación: tema oscuro con jerarquía de colores (azul = acción, rojo = destructivo), 4-6 botones por pestaña, sin texto irrelevante. El diseño anterior (blancos intensos) ya fue corregido. | 0 |
| 9 | Ayuda para reconocer y recuperarse de errores | Errores del login en línea bajo el campo; en operaciones, MessageBox con el mensaje real de la API + barra de estado. **Fallo menor:** la barra de estado muestra "No se pudo completar la operación" genérica mientras el detalle va en la ventana. | 1 |
| 10 | Ayuda y documentación | Etiqueta "Doble clic en una fila para editar o eliminar" en el catálogo. **Falta:** no hay ayuda contextual en Venta (qué es "Ver asientos") ni guía del flujo para un vendedor nuevo. | 1 |

**Métrica de la evaluación experta:** 8 hallazgos (0 de severidad ≥ 3; 8 de severidad 1), 2 heurísticas sin hallazgos. Sin problemas críticos; todos los hallazgos son de severidad cosmética/menor y varios ya fueron resueltos (ver mejoras).

## 2. Walkthrough cognitivo — tarea: "vender un pasajero nuevo"

Preguntas por paso: ¿qué espera el usuario? · ¿ve la acción correcta? · ¿la acción da feedback?

| Paso | Acción | ¿Es visible? | ¿Feedback? | Hallazgo |
|---|---|---|---|---|
| 1 | Abrir la app e ingresar (admin/admin123) | Sí: campos con placeholder y botón "Ingresar" | Sí: error en línea si falla | — |
| 2 | Ir a la pestaña "Pasajeros" | Sí: nombres de pestañas claros | Se cargan los existentes | — |
| 3 | Registrar DNI + nombre | Sí | "Operación completada" en la barra | — |
| 4 | Volver a "Venta de pasajes" | Sí | La pestaña recarga sus listas al entrar (`Enter`) | El usuario debe intuir que hay que regresar; no hay enlace "registrar pasajero" desde la venta |
| 5 | Elegir viaje | Combo con trayecto + fecha visible | Muestra el precio al elegir | — |
| 6 | Elegir pasajero | Combo con nombres | — | — |
| 7 | Elegir asiento libre | Combo solo con asientos disponibles | Botón "Ver asientos" refresca y muestra precio | "Ver asientos" suena a visualizar butacas; en realidad refresca disponibilidad |
| 8 | "Vender" y confirmar | Botón azul destacado | Confirmación con el monto y luego grilla actualizada | — |

**Resultado:** la tarea se completa sin ayuda, pero con dos fricciones menores (pasos 4 y 7). El walkthrough confirmó que el flujo es viable para un usuario sin entrenamiento previo más allá de leer la etiqueta de ayuda.

## 3. Métricas con usuarios (instrumento listo, recolección pendiente)

Las métricas de aceptación requieren respuestas **reales** (no se inventan datos). Instrumento de recolección:

- **CSAT** (1 pregunta): "Del 1 al 5, ¿qué tan satisfecho quedaste con el sistema?"
  `CSAT = (respuestas con 4 o 5) / (total de respuestas) × 100`
- **SUS** (10 preguntas alternando afirmaciones positivas/negativas, escala 1-5):
  `SUS = (Σ puntos ítems impares − 10) + (50 − Σ puntos ítems pares)` … en su forma estándar: `(suma_impares − 10 + 50 − suma_pares) × 2.5`, rango 0-100. Umbral aceptable ≥ 68.
  - Ítems impares (1,3,5,7,9): `puntaje − 1`; ítems pares (2,4,6,8,10): `5 − puntaje`; total × 2.5.

Ejemplo de cálculo con el formato (sustituir por respuestas reales al aplicar el cuestionario con al menos 5 usuarios):

| | i1 | i2 | i3 | i4 | i5 | i6 | i7 | i8 | i9 | i10 | Σ impares | Σ pares | SUS |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Usuario 1 | – | – | – | – | – | – | – | – | – | – | – | – | *(pendiente)* |

## 4. Mejoras propuestas por la evaluación (ya implementadas)

| Hallazgo | Mejora implementada |
|---|---|
| Blancos intensos (heurística 8) | Paleta completa rebajada: texto `#A3ABC0`, títulos `#B8BFCE`, cabeceras de grilla apagadas |
| Sin jerarquía visual (heurística 8) | Código de color por función: azul = acción, rojo apagado = Eliminar/Cancelar venta |
| Errores solo en ventanas modales (heurística 9) | Errores del login en línea bajo el campo; validación de campos vacíos antes de enviar |
| No se ve el estado del login (heurística 1) | Botón "Ingresando..." + placeholders que guían qué escribir |
| Cerrar sesión inexistente (heurística 3) | Botón "Cerrar sesión" en la cabecera con confirmación, vuelve al login |
| Calendario blanco en tema oscuro (heurística 8) | Selector de fecha estilizado al tema |

**Pendientes (propuestas, no implementadas):** unificar nombres de botones (Guardar/Registrar), indicador de carga en operaciones con la API, ayuda contextual en "Ver asientos", y enlace "registrar pasajero" desde la pestaña de venta.

## 5. Evidencias

- Interfaz actual: `Pasajes.Desktop/Tema.cs` (paleta y estilos), `Login.cs`, `Principal.cs`, `Operaciones.cs`.
- Mejoras aplicadas durante esta iteración: historial de cambios de esta sesión en los archivos anteriores.
