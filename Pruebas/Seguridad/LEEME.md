# Evaluación de seguridad (verificación manual ejecutada)

Solo sobre la API propia en 127.0.0.1:5080, con base de datos de prueba. **OWASP ZAP fue omitido por decisión del equipo** (sin instalación ni escaneo automatizado).

Se ejecutaron 8 verificaciones manuales: GET /viajes y POST /buses sin token (401), login con clave incorrecta (401), login de vendedor válido (200), lectura de catálogo con rol vendedor (200), escritura de catálogo con rol vendedor (403), escritura con administrador (204) y token inventado (401).

**Resultados e interpretación:** ver `informe.md` (tabla de casos, hallazgos relacionados con el OWASP Top 10 2021 — A01, A05, A07, A02 — con severidad y análisis). Evidencia cruda: `evidencia-manual.txt`.
