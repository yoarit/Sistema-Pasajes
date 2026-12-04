# Avance 02 - operaciones de pasajes
Meta estimada: 45% del proyecto académico, no porcentaje medido de cobertura ni nota.
Se conserva el catálogo anterior y se incorpora acceso local de administrador y vendedor, programación de viajes, registro de pasajeros, venta por asiento, cancelación e historial.

## Verificación manual pendiente
| Caso | Resultado esperado |
|---|---|
| Acceso incorrecto | No permite ingresar |
| Vendedor intenta modificar buses por API | HTTP 403 |
| Registrar viaje futuro | Aparece en viajes |
| DNI de menos de ocho dígitos | Rechazado |
| Vender asiento libre | Registra precio de ruta |
| Vender asiento ocupado | Rechazado |
| Cancelar venta | Asiento disponible nuevamente |
| Asiento fuera de capacidad | Rechazado |

Las pruebas nuevas son de integración SQLite, aún no ejecutadas. Quedan Moq, TDD real, rendimiento, seguridad, usabilidad, cobertura y CI/CD. No se implementa administración de cuentas: dos cuentas locales configuradas por variables de entorno; sesiones en memoria hasta reiniciar la API. No usar datos reales ni exponer a internet.
