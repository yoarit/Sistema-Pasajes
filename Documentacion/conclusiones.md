# Conclusiones y reflexión global

## 1. Conclusiones derivadas de los resultados

1. **La estrategia por riesgos se validó con datos:** los tres riesgos de mayor puntuación de la matriz (doble venta, acceso sin permiso, rendimiento) fueron exactamente los que las pruebas tocaron: las 28 unitarias cubren venta/asisento/autorización, la verificación de seguridad confirmó el control de acceso (8/8 casos conformes) y la carga encontró el punto de saturación (100 → 200 usuarios). La matriz no fue un ejercicio decorativo.

2. **El sistema es sólido en su alcance local:** 28/28 pruebas en verde, cobertura de 95.69% de líneas y 87.14% de ramas, pipeline verde en 59 s y cero errores de carga hasta 100 usuarios con p95 ≤ 8 ms. Para el uso previsto (demostración local con pocos usuarios) hay amplio margen.

3. **Los no funcionales son el techo real:** el único fallo de carga (0.35% de errores a 200 usuarios) tuvo causa raíz de diseño (I/O síncrono sobre el thread pool) y no de lógica de negocio. La calidad funcional no garantiza calidad bajo concurrencia.

4. **La seguridad responde pero tiene deuda:** los controles 401/403/200 funcionan en los 8 casos probados, pero los hallazgos medios (tokens sin expiración, login sin límite de intentos) serían bloqueantes en un despliegue real. Se omitió el escaneo automatizado con ZAP por decisión del equipo, por lo que la evidencia de seguridad es manual e interpretada contra el OWASP Top 10.

5. **La usabilidad mejora de forma medible:** la evaluación heurística detectó 8 hallazgos (todos de severidad ≤ 1, sin críticos) y varias mejoras ya están implementadas (paleta rebajada, errores en línea, botón de salida, código de color por función). Lo que falta no es diseño sino datos: SUS/CSAT requieren respuestas reales de usuarios.

6. **El proceso de pruebas maduró por incrementos:** TDD dentro de la construcción (2 ciclos con 6 commits), integración al cerrar cada avance, no funcionales en el avance de calidad y CI/CD continuo después. Los defectos DEF-007 y DEF-008 muestran el ciclo completo (detectado → rojo → corregido → cerrado).

## 2. Reflexión sobre lo aprendido

- **Cobertura no es calidad completa:** 95.69% de líneas convive con 0% de cobertura automática en `Pasajes.API` y `Pasajes.Desktop`; entender qué *no* mide el reporte (y por qué: capa de presentación y endpoints) valió más que el porcentaje mismo.
- **Un síntoma puede enmascarar la causa:** los 401 en la carga parecían un problema de autenticación y eran la cascada de un timeout; los 5 porqués evitaron corregir lo equivocado.
- **Evidencia o no existe:** los placeholders "[CAPTURA AQUÍ]" y los planes sin ejecutar (JMeter, ZAP, SUS) enseñaron que documentar la intención no acredita el resultado; esta iteración priorizó ejecutar y medir antes que afirmar.
- **Trabajar contra una rúbrica exige honestidad de datos:** no se inventaron respuestas de usuarios ni se presentó un escaneo que no se hizo; las carencias quedaron registradas como pendientes con plan.

## 3. Qué mejoraríamos

| Área | Mejora | Impacto esperado |
|---|---|---|
| Rendimiento | Handlers asíncronos + requisito de p95 < 500 ms con 50 usuarios | Eliminar DEF-003 (timeouts a 200 hilos) |
| Seguridad | Expiración de token, límite de intentos en `/login`, mensajes de error genéricos | Cerrar DEF-001, DEF-002, DEF-004 |
| Pruebas | Escaneo automatizado con OWASP ZAP, prueba de `EliminarRuta`, automatizar un caso de la API con `WebApplicationFactory` | Cubrir el 4.31% faltante y la capa de API |
| Usabilidad | Recolectar SUS/CSAT con ≥ 5 usuarios reales, unificar nombres de botones, indicador de carga | Cerrar la métrica de aceptación y los hallazgos restantes |
| Proceso | Actualizar las acciones del pipeline (warning de Node.js 20) y añadir un paso de prueba de carga ligera opcional | Mantener el pipeline sin deuda técnica |
