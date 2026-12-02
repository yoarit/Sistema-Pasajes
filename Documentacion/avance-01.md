# Avance 01 — catálogo de buses y rutas
## Alcance
Registrar, listar, editar y eliminar buses y rutas. Validar placas, capacidades, ciudades y precios. Persistir datos con SQLite. Interfaz de escritorio conectada a API local.
## Plan inicial de pruebas
| Caso | Acción | Resultado esperado |
|---|---|---|
| CP01 | Registrar ABC-123 con 40 asientos | Bus registrado |
| CP02 | Registrar la misma placa | Rechazo |
| CP03 | Registrar capacidad 0 por API | Rechazo |
| CP04 | Registrar Arequipa-Cusco a 65.50 | Ruta registrada |
| CP05 | Registrar Arequipa-Arequipa | Rechazo |
| CP06 | Editar y eliminar bus | Cambios persistidos |

Estado de ejecución: pendiente. Registrar resultados reales al ejecutar en Windows. La capacidad máxima de 80 y el precio máximo de S/ 10000 son supuestos iniciales del proyecto.
